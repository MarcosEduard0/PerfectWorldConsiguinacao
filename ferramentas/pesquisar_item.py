"""Teste delimitado: preencher Edt_Search e acionar Btn_Search uma única vez."""
import argparse
import ctypes as c
from ctypes import wintypes as w
from datetime import datetime,timezone
import json
from pathlib import Path
import time
from cliente_leitura import Reader,window_info,u
from inspecionar_loja import lookup
from ler_pagina import control,text,snapshot,save
import consultar_aba  # Declara somente a assinatura SendMessageTimeoutW; não executa ações.

def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--pid',type=int,required=True);p.add_argument('--hwnd',type=int,required=True)
    p.add_argument('--item',required=True);p.add_argument('--output',type=Path,required=True)
    p.add_argument('--expected-item',help='Nome exato esperado nas ofertas; pode diferir do texto pesquisado.')
    p.add_argument('--executar',action='store_true');args=p.parse_args()
    expected=args.expected_item or args.item
    root=Path(__file__).resolve().parents[1];target=args.output.resolve();target.relative_to(root)
    log=target.with_suffix('.pesquisa.json')
    if target.exists() or log.exists() or target.with_suffix('.csv').exists():raise FileExistsError(target)
    if not args.executar:print('Sem --executar: nenhuma entrada enviada.');return
    if not 1<=len(args.item)<=80 or any(ord(x)>0xffff or not x.isprintable() for x in args.item):
        raise ValueError('Nome inválido para pesquisa.')
    target.parent.mkdir(parents=True,exist_ok=True);events=[];u.SetProcessDPIAware()
    def event(kind,**fields):
        events.append(dict(utc=datetime.now(timezone.utc).isoformat(),kind=kind,**fields))
        log.write_text(json.dumps(dict(query=args.item,expected_item=expected,events=events),ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    try:
        with Reader(args.pid) as r:
            identity=r.identity();ui=int(identity['ui'],16)
            dialog=lookup(r,ui+0x3f0,'Win_ShopItemList',8,0x10)
            if r.u64(dialog)!=r.base+0x14a2e18 or not r.u8(dialog+0xd8):raise ValueError('Loja não disponível.')
            def message(code,key=0,position=0):
                if r.identity()!=identity:raise ValueError('Identidade mudou antes da entrada.')
                value=c.c_size_t()
                if not u.SendMessageTimeoutW(args.hwnd,code,key,position,0x2,2000,c.byref(value)):
                    raise c.WinError(c.get_last_error())
                time.sleep(0.025)
            def click(name):
                if name not in ('Edt_Search','Btn_Search'):raise ValueError('Controle fora do escopo de pesquisa.')
                info=window_info(args.hwnd,args.pid)
                if info['minimized']:raise ValueError('Janela minimizada.')
                if lookup(r,ui+0x3f0,'Win_ShopItemList',8,0x10)!=dialog or not r.u8(dialog+0xd8):
                    raise ValueError('Diálogo mudou.')
                address=control(r,dialog,name)
                if not r.u8(address+0xa8):raise ValueError('Controle indisponível.')
                x=r.i32(dialog+0xe0)+r.i32(address+0xb4)
                y=r.i32(dialog+0xe4)+r.i32(address+0xb8)
                width=r.i32(address+0xbc);height=r.i32(address+0xc0)
                if not(1<=width<=512 and 1<=height<=128 and 0<=x<x+width<=info['client_size'][0]
                       and 0<=y<y+height<=info['client_size'][1]):raise ValueError('Geometria inválida.')
                position=((y+height//2)<<16)|(x+width//2)
                event('click_prepared',control=name,position_client=[x+width//2,y+height//2])
                pressed=False
                try:
                    message(0x200,position=position)
                    message(0x201,1,position);pressed=True
                    message(0x202,position=position);pressed=False
                finally:
                    if pressed:
                        # Soltar um botão aceito não repete o clique de negócio.
                        message(0x202,position=position)
                event('click_delivered',control=name)
            previous=text(r,dialog,'Edt_Search')
            event('initial',identity=identity,previous_query=previous,
                  mechanism='Mensagens normais de teclado/mouse; leitura ReadProcessMemory. Sem transações.')
            if len(previous)>128:raise ValueError('Pesquisa anterior além do limite de limpeza.')
            click('Edt_Search')
            # END cancela seleção/move o cursor. Backspace não depende de Ctrl+A/global key state.
            message(0x100,0x23);message(0x101,0x23)
            for _ in previous:message(0x102,8)
            if text(r,dialog,'Edt_Search')!='':raise ValueError('Campo não ficou vazio; não digitar nem pesquisar.')
            for char in args.item:message(0x102,ord(char))
            actual=text(r,dialog,'Edt_Search')
            if actual!=args.item:raise ValueError('Texto recebido diferente do solicitado: '+repr(actual))
            event('query_verified',query=actual)
            click('Btn_Search')
            deadline=time.monotonic()+8
            while time.monotonic()<deadline:
                time.sleep(0.25)
                try:result=snapshot(r,expected)
                except ValueError:continue
                if result['rows']:
                    save(result,target);event('offers_read',side=result['side'],count=result['offers_read'])
                    print(json.dumps(events[-1],ensure_ascii=True));return
            lst=control(r,dialog,'Lst_Search')
            state=dict(query=text(r,dialog,'Edt_Search'),list_address=hex(lst),list_flag_a8=r.u8(lst+0xa8),
                       list_geometry=[r.i32(lst+o) for o in (0xb4,0xb8,0xbc,0xc0)],
                       first_name=text(r,dialog,'Lbl_Name1'))
            event('observation_required',state=state)
            print(json.dumps(events[-1],ensure_ascii=True))
    except Exception as exc:event('stopped',error=str(exc));raise

if __name__=='__main__':main()
