"""Exporta somente a página AUI já carregada. Não pesquisa nem envia comandos."""
import argparse
import csv
from datetime import datetime, timezone
import json
from pathlib import Path
import re
import time
from cliente_leitura import Reader
from inspecionar_loja import lookup

ITEM='Morte do Demônio Ancião Bruto'

class SnapshotPending(ValueError):
    """Atualização da interface; só observar novamente, sem reenviar ações."""

def control(r,dialog,name):
    address=lookup(r,dialog+0x288,name)
    if r.u64(address+0x18)!=dialog or r.text(r.u64(address+0x28))!=name:
        raise ValueError('Nome/pai do controle mudou: '+name)
    return address

def text(r,dialog,name):
    address=control(r,dialog,name); pointer=r.u64(address+0xe8)
    value=r.text(pointer,wide=True,limit=256) if pointer else ''
    latest=r.u64(address+0xe8)
    if pointer!=latest:
        current=r.text(latest,wide=True,limit=256) if latest else ''
        if current!=value: raise SnapshotPending('Texto mudou durante leitura: '+name)
    return value

def read_page(r,expected_item=ITEM):
    identity=r.identity(); ui=int(identity['ui'],16)
    dialog=lookup(r,ui+0x3f0,'Win_ShopItemList',8,0x10)
    if r.u64(dialog)!=r.base+0x14a2e18 or not r.u8(dialog+0xd8):
        raise ValueError('Diálogo esperado não está visível/tipo incorreto.')
    rows=[]
    for index in range(1,21):
        item=text(r,dialog,f'Lbl_Name{index}')
        money=text(r,dialog,f'Lbl_Money{index}')
        quantity=text(r,dialog,f'Img_{index}')
        if not item and not money: continue
        if bool(item)!=bool(money): raise SnapshotPending('Linha sendo atualizada: '+str(index))
        if item!=expected_item: raise ValueError('Outro item na pesquisa: '+item)
        if not re.fullmatch(r'[0-9]{1,3}(?:,[0-9]{3})*|[0-9]+',money):
            raise ValueError('Preço não reconhecido: '+repr(money))
        if quantity and (not quantity.isascii() or not quantity.isdecimal()):
            raise ValueError('Quantidade não reconhecida: '+repr(quantity))
        rows.append(dict(slot=index,item_name=item,listed_price_coins=int(money.replace(',','')),
                         price_text=money,quantity_text=quantity,
                         quantity_shown=int(quantity) if quantity else None))
    radio={name:r.u8(control(r,dialog,name)+0x1a9) for name in ('Rdo_Sell','Rdo_Buy')}
    if radio=={'Rdo_Sell':1,'Rdo_Buy':0}: side='vendendo'
    elif radio=={'Rdo_Sell':0,'Rdo_Buy':1}: side='comprando'
    else: raise ValueError('Seleção das abas indefinida: '+repr(radio))
    result=dict(identity=identity,dialog_address=hex(dialog),side=side,radio_checked=radio,
                search_text=text(r,dialog,'Edt_Search'),button_action=text(r,dialog,'Btn_1'),rows=rows)
    expected_label={'vendendo':'Comprar','comprando':'Vender'}[side]
    if result['button_action']!=expected_label:
        raise SnapshotPending('Aba e texto dos botões ainda não estão coerentes.')
    if r.identity()!=identity or lookup(r,ui+0x3f0,'Win_ShopItemList',8,0x10)!=dialog or not r.u8(dialog+0xd8):
        raise ValueError('Identidade/diálogo mudou durante captura.')
    return result

def snapshot(r,expected_item=ITEM):
    for attempt in range(4):
        try:
            a=read_page(r,expected_item); time.sleep(0.15); b=read_page(r,expected_item)
            if a==b: break
        except SnapshotPending: pass
        time.sleep(0.1)
    else: raise SnapshotPending('Página mudou durante captura; nenhum resultado publicado.')
    b.update(captured_utc=datetime.now(timezone.utc).isoformat(),
             expected_item=expected_item,
             source='ReadProcessMemory dos controles AUI; sem OCR.',
             coverage='Somente a página visível já carregada; índice e total de páginas ainda não determinados.',
             quantity_note='Texto vazio preservado como null; não inferir quantidade 1 sem validação adicional.',
             offers_read=len(b['rows']),
             minimum_listed_price=min((x['listed_price_coins'] for x in b['rows']),default=None),
             maximum_listed_price=max((x['listed_price_coins'] for x in b['rows']),default=None))
    return b

def save(result,target):
    root=Path(__file__).resolve().parents[1]; target=target.resolve(); target.relative_to(root)
    csv_path=target.with_suffix('.csv')
    if target.exists() or csv_path.exists(): raise FileExistsError(target)
    target.parent.mkdir(parents=True,exist_ok=True)
    target.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    with csv_path.open('w',encoding='utf-8-sig',newline='') as f:
        columns=['slot','item_name','listed_price_coins','price_text','quantity_text','quantity_shown']
        writer=csv.DictWriter(f,fieldnames=columns,delimiter=';');writer.writeheader();writer.writerows(result['rows'])

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--pid',type=int,required=True)
    p.add_argument('--item',default=ITEM,help='Nome exato do item esperado nas ofertas.')
    p.add_argument('--output',type=Path,required=True);args=p.parse_args()
    with Reader(args.pid) as r: result=snapshot(r,args.item)
    save(result,args.output)
    print(json.dumps({k:result[k] for k in ('side','captured_utc','offers_read','minimum_listed_price','maximum_listed_price')},ensure_ascii=True))

if __name__=='__main__':main()
