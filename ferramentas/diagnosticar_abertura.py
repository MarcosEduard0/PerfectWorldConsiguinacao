"""Inspeção passiva do menu e dados em cache. Abrir exige --executar explicitamente."""
import argparse
import ctypes as c
from ctypes import wintypes as w
from datetime import datetime, timezone
import json
from pathlib import Path
import time
from cliente_leitura import Reader, window_info, u
from inspecionar_loja import lookup

parser = argparse.ArgumentParser()
parser.add_argument('--pid', type=int, required=True)
parser.add_argument('--hwnd', type=int, required=True)
parser.add_argument('--output', type=Path, required=True)
parser.add_argument('--executar', action='store_true')
parser.add_argument('--criacao-esperada', type=int)
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
output = args.output.resolve(); output.relative_to(root)
if output.exists(): raise FileExistsError(output)

def dialog(r, identity, name):
    try:
        address = lookup(r, int(identity['ui'],16)+0x3f0, name, 8, 0x10)
    except LookupError: return None
    if r.text(r.u64(address+0x80), limit=128) != name: raise ValueError('Nome de janela divergente')
    return dict(name=name, address=hex(address), vtable_rva=hex(r.u64(address)-r.base),
        visible=r.u8(address+0xd8), x=r.i32(address+0xe0), y=r.i32(address+0xe4))

def control(r, parent, name):
    address = lookup(r, parent+0x288, name)
    if r.u64(address+0x18)!=parent or r.text(r.u64(address+0x28),limit=128)!=name:
        raise ValueError('Nome ou pai divergente')
    return dict(name=name,address=hex(address),vtable_rva=hex(r.u64(address)-r.base),enabled=r.u8(address+0xa8),
        x=r.i32(address+0xb4),y=r.i32(address+0xb8),width=r.i32(address+0xbc),height=r.i32(address+0xc0))

def inspect(r):
    identity=r.identity()
    dialogs=[d for name in ('Win_Main4','Win_Main4b','Win_ShopList','Win_ShopItemList') if (d:=dialog(r,identity,name))]
    controls=[]
    for d in dialogs:
        if d['name'] in ('Win_Main4','Win_Main4b'):
            try: controls.append(dict(parent=d,control=control(r,int(d['address'],16),'Btn_OfflineShop')))
            except LookupError: pass
    cache=[]
    for d in dialogs:
        if d['name']!='Win_ShopItemList': continue
        addr=int(d['address'],16)
        def text(name):
            ctrl=control(r,addr,name)
            return r.text(r.u64(int(ctrl['address'],16)+0xe8),wide=True,limit=256)
        rows=[]
        for i in range(1,21):
            name=text(f'Lbl_Name{i}');price=text(f'Lbl_Money{i}')
            if name or price: rows.append(dict(slot=i,name=name,price=price))
        cache.append(dict(visible=d['visible'],query=text('Edt_Search'),rows=rows,
            note='Dados do objeto, possivelmente em cache quando janela fechada; não é pesquisa nova.'))
    if r.identity()!=identity: raise ValueError('Identidade mudou')
    return dict(identity=identity,window=window_info(args.hwnd,args.pid),dialogs=dialogs,menu=controls,cached_item_list=cache)

with Reader(args.pid) as reader:
    result=dict(captured_utc=datetime.now(timezone.utc).isoformat(),before=inspect(reader),sent_click=False)
    if args.executar:
        output.parent.mkdir(parents=True,exist_ok=True)
        def save(): output.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
        try:
            identity=result['before']['identity']
            if args.criacao_esperada!=reader.created: raise ValueError('Instância divergente da autorizada')
            if any(d['visible'] for d in result['before']['dialogs'] if d['name'] in ('Win_ShopList','Win_ShopItemList')):
                raise ValueError('Consignação já aberta; não clicar no alternador')
            candidates=[m for m in result['before']['menu'] if m['parent']['visible'] and m['control']['enabled']]
            if len(candidates)!=1: raise ValueError('Menu ausente ou ambíguo')
            chosen=candidates[0];ctrl=chosen['control'];parent=chosen['parent'];size=result['before']['window']['client_size']
            x=parent['x']+ctrl['x'];y=parent['y']+ctrl['y'];width=ctrl['width'];height=ctrl['height']
            if not (1<=width<=128 and 1<=height<=128 and x>=0 and y>=0 and x+width<=size[0] and y+height<=size[1]):
                raise ValueError('Geometria fora da janela')
            u.GetForegroundWindow.argtypes=[];u.GetForegroundWindow.restype=w.HWND
            u.SetForegroundWindow.argtypes=[w.HWND];u.SetForegroundWindow.restype=w.BOOL
            u.SetForegroundWindow(args.hwnd)
            time.sleep(.15)
            if u.GetForegroundWindow()!=args.hwnd: raise ValueError('Não foi possível confirmar foco; nenhum clique enviado')
            if reader.identity()!=identity or inspect(reader)['menu']!=result['before']['menu']:
                raise ValueError('Estado do menu mudou; interrompido')
            u.SendMessageTimeoutW.argtypes=[w.HWND,w.UINT,c.c_size_t,c.c_ssize_t,w.UINT,w.UINT,c.POINTER(c.c_size_t)]
            u.SendMessageTimeoutW.restype=c.c_size_t
            point=((y+height//2)<<16)|(x+width//2)
            result['click_target']=dict(parent=parent['name'],control=ctrl['name'],x=x+width//2,y=y+height//2)
            save()
            def send(message,wparam):
                if reader.identity()!=identity: raise ValueError('Identidade mudou antes da entrada')
                value=c.c_size_t()
                if not u.SendMessageTimeoutW(args.hwnd,message,wparam,point,2,2000,c.byref(value)):
                    raise c.WinError(c.get_last_error())
            send(0x200,0)
            result['sent_click']=True;save()
            pressed=False
            try:
                send(0x201,1);pressed=True
                time.sleep(.04)
                send(0x202,0);pressed=False
            finally:
                if pressed: send(0x202,0)
            deadline=time.monotonic()+8
            result['success']=False
            while time.monotonic()<deadline:
                time.sleep(.2)
                after=inspect(reader)
                if after['identity']!=identity: raise ValueError('Identidade mudou após clique; sem reenvio')
                if any(d['visible'] for d in after['dialogs'] if d['name'] in ('Win_ShopList','Win_ShopItemList')):
                    result['after']=after;result['success']=True;break
            if not result['success']: raise TimeoutError('Abertura incerta no prazo; não repetir clique')
        except Exception as error:
            result['success']=False;result['error']=str(error)
        save()
output.parent.mkdir(parents=True,exist_ok=True)
output.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(result,ensure_ascii=True,indent=2))
