"""Inspeção delimitada dos objetos AUI da consignação. Nenhuma entrada no jogo."""
import argparse
from datetime import datetime, timezone
import json
from pathlib import Path
from cliente_leitura import Reader

def lookup(r,table,name,key_offset=0x10,value_offset=8):
    buckets=r.u64(table+0x10); capacity=r.u64(table+0x28)
    if not 1 <= capacity <= 100000: raise ValueError(f'Tabela inválida: {table:x}/{capacity}')
    h=0
    for char in name: h=(h*31+ord(char))&0xffffffff
    entry=r.u64(buckets+(h%capacity)*8); seen=set()
    while entry:
        if entry in seen or len(seen)>=256: raise ValueError('Ciclo/limite na tabela AUI')
        seen.add(entry)
        if r.text(r.u64(entry+key_offset),limit=128)==name:
            value=r.u64(entry+value_offset)
            if value!=r.u64(entry+value_offset): raise ValueError('Tabela mudou durante captura')
            return value
        entry=r.u64(entry)
    raise LookupError(name)

def inspect(r):
    identity=r.identity(); ui=int(identity['ui'],16)
    dialog=lookup(r,ui+0x3f0,'Win_ShopItemList',8,0x10)
    name=r.text(r.u64(dialog+0x80),limit=128)
    if name!='Win_ShopItemList' or not r.u8(dialog+0xd8): raise ValueError('Loja não está visível')
    names=['Edt_Search','Btn_Search','Btn_PageUp','Btn_PageDown','Rdo_Sell','Rdo_Buy',
           'Lbl_Name1','Lbl_Price1','Lbl_Name2','Lbl_Price2','Img_Item1','Img_Item2']
    controls=[]
    # Descoberta em objetos conhecidos, sem varrer outras regiões do processo.
    for control_name in names:
        try:
            control=lookup(r,dialog+0x288,control_name)
            if r.u64(control+0x18)!=dialog or r.text(r.u64(control+0x28))!=control_name:
                raise ValueError('Pai/nome inválidos')
            row=dict(name=control_name,address=hex(control),vtable_rva=hex(r.u64(control)-r.base),
                     enabled=r.u8(control+0xa8),geometry=[r.i32(control+o) for o in (0xb4,0xb8,0xbc,0xc0)],texts=[])
            for offset in range(0x30,0x190,8):
                pointer=r.u64(control+offset)
                if not 0x10000<=pointer<0x7fffffffffff: continue
                for wide in (False,True):
                    try:
                        text=r.text(pointer,wide=wide,limit=160)
                        if text and all(char.isprintable() and ord(char)<0x250 for char in text) and any(char.isalnum() for char in text):
                            row['texts'].append(dict(offset=hex(offset),pointer=hex(pointer),wide=wide,text=text))
                    except (OSError,ValueError,UnicodeError): pass
            controls.append(row)
        except (LookupError,ValueError,OSError) as exc: controls.append(dict(name=control_name,error=str(exc)))
    # Metadados do diálogo e métodos virtuais: próximos alvos de análise estática.
    vtable=r.u64(dialog)
    result=dict(identity=identity,dialog=dict(address=hex(dialog),name=name,vtable_rva=hex(vtable-r.base),
        position=[r.i32(dialog+0xe0),r.i32(dialog+0xe4)],
        virtual_methods=[hex(r.u64(vtable+i*8)) for i in range(40)]),controls=controls)
    if lookup(r,ui+0x3f0,name,8,0x10)!=dialog or not r.u8(dialog+0xd8) or r.identity()!=identity:
        raise ValueError('Estado mudou durante captura')
    return result

def main():
    p=argparse.ArgumentParser(); p.add_argument('--pid',type=int,required=True)
    p.add_argument('--output',type=Path,required=True); args=p.parse_args()
    root=Path(__file__).resolve().parents[1]; target=args.output.resolve(); target.relative_to(root)
    if target.exists(): raise FileExistsError(target)
    with Reader(args.pid) as reader: result=inspect(reader)
    result['captured_utc']=datetime.now(timezone.utc).isoformat()
    target.parent.mkdir(parents=True,exist_ok=True)
    target.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    print(json.dumps(result,ensure_ascii=False,indent=2))

if __name__=='__main__': main()
