"""Troca uma única aba normal da consignação e lê; nunca aciona negociação."""
import argparse
import ctypes as c
from ctypes import wintypes as w
from datetime import datetime, timezone
import json
from pathlib import Path
import time
from cliente_leitura import Reader,window_info,u
from ler_pagina import ITEM,snapshot,control,save

u.SendMessageTimeoutW.argtypes=[w.HWND,w.UINT,w.WPARAM,w.LPARAM,w.UINT,w.UINT,c.POINTER(c.c_size_t)]
u.SendMessageTimeoutW.restype=w.LPARAM

def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--pid',type=int,required=True);p.add_argument('--hwnd',type=int,required=True)
    p.add_argument('--side',choices=['vendendo','comprando'],required=True)
    p.add_argument('--item',default=ITEM)
    p.add_argument('--output',type=Path,required=True);p.add_argument('--executar',action='store_true')
    args=p.parse_args(); root=Path(__file__).resolve().parents[1]
    target=args.output.resolve(); target.relative_to(root)
    log=target.with_suffix('.interacao.json')
    if target.exists() or log.exists(): raise FileExistsError(target)
    events=[]; started=datetime.now(timezone.utc).isoformat()
    u.SetProcessDPIAware()
    def event(kind,**fields):
        events.append(dict(utc=datetime.now(timezone.utc).isoformat(),kind=kind,**fields))
        log.write_text(json.dumps(dict(started_utc=started,events=events),ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    try:
        with Reader(args.pid) as r:
            before=snapshot(r,args.item);info=window_info(args.hwnd,args.pid)
            if info['minimized']: raise ValueError('Janela minimizada.')
            if before['side']==args.side:
                event('already_selected',side=args.side);save(before,target);return
            if not args.executar:
                print('Sem --executar: nenhum comando enviado.');return
            dialog=int(before['dialog_address'],16)
            name={'comprando':'Rdo_Buy','vendendo':'Rdo_Sell'}[args.side]
            address=control(r,dialog,name)
            if not r.u8(address+0xa8): raise ValueError('Aba desabilitada.')
            dx=r.i32(dialog+0xe0);dy=r.i32(dialog+0xe4)
            x=dx+r.i32(address+0xb4);y=dy+r.i32(address+0xb8)
            width=r.i32(address+0xbc);height=r.i32(address+0xc0)
            if not (1<=width<=512 and 1<=height<=128 and 0<=x<x+width<=info['client_size'][0]
                    and 0<=y<y+height<=info['client_size'][1]): raise ValueError('Geometria inválida.')
            x+=width//2;y+=height//2;position=(y<<16)|x
            current=snapshot(r,args.item)
            if any(current[k]!=before[k] for k in ('identity','dialog_address','side','rows')):
                raise ValueError('Estado mudou antes do clique.')
            event('single_tab_click_prepared',control=name,position_client=[x,y],pid=args.pid,hwnd=args.hwnd,
                  mechanism='Mensagens normais de mouse ao HWND; sem chamada remota ou escrita de memória.')
            for message,keys in ((0x200,0),(0x201,1),(0x202,0)):
                value=c.c_size_t()
                if not u.SendMessageTimeoutW(args.hwnd,message,keys,position,0x2,2000,c.byref(value)):
                    raise c.WinError(c.get_last_error())
                event('message_delivered',message=hex(message))
                time.sleep(0.05)
            # Somente observar após o único clique. Não repetir em timeout.
            deadline=time.monotonic()+8
            while time.monotonic()<deadline:
                time.sleep(0.3)
                try: after=snapshot(r,args.item)
                except ValueError: continue
                if after['identity']!=before['identity']: raise ValueError('Identidade mudou.')
                if after['side']==args.side and after['rows']!=before['rows']:
                    save(after,target)
                    event('page_read',side=after['side'],offers=after['offers_read'],
                          minimum=after['minimum_listed_price'],maximum=after['maximum_listed_price'])
                    print(json.dumps(events[-1],ensure_ascii=True));return
            raise TimeoutError('Resultado da mudança de aba incerto; não houve reenvio.')
    except Exception as exc:
        event('stopped',error=str(exc));raise

if __name__=='__main__':main()
