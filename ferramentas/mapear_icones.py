"""Mapeia itens do catálogo ao atlas original, somente leitura e sem recortar imagens."""
import hashlib
import json
from pathlib import Path
import re
import struct
import sys

root=Path(__file__).resolve().parents[1]
workspace=root.parents[1]
seledit=root.parent/'sELedit'
# Codec já validado no workspace; usado só nesta ferramenta investigativa.
sys.path.insert(0,str(root.parent/'Perfect World Astrolabio/investigacao/scripts'))
from elements_codec import Reader,read_header,read_list,decompress_record

elements=workspace/'Codigos PW/elements.data'
atlas=workspace/'Codigos PW/sufaces'
profile=json.loads((seledit/'investigacao/elements-profile.json').read_text(encoding='utf-8'))['lists']
cfg=(seledit/'sELedit/configs/PW_1.8.9_v604.cfg').read_text(encoding='utf-8-sig').splitlines()
layouts={}
for n,line in enumerate(cfg):
    if re.match(r'^\d+ - ',line):
        layouts[int(line.split(' ')[0])-1]=(cfg[n+2].split(';'),cfg[n+3].split(';'))
catalog=json.loads((root/'dotnet/CotacaoForja/Data/receitas.json').read_text(encoding='utf-8'))
wanted=set()
for material in catalog['materials']:
    wanted.update(x for x in (material['name'],material['expectedOfferName']) if x)
    wanted.update(c['expectedOfferName'] for c in material.get('conversions',[]))
index=(atlas/'iconlist_ivtrm.txt').read_text(encoding='cp936').splitlines()
cell_w,cell_h,rows,cols=map(int,index[:4])
normalize=lambda s:s.replace('\\','/').rsplit('/',1)[-1].casefold()
positions={}
for i,name in enumerate(index[4:]):
    positions.setdefault(normalize(name),[]).append(i)
data=elements.read_bytes();reader=Reader(data);header=read_header(reader);matches=[]
for p in profile:
    info,entries=read_list(reader,p['index'],p['name'])
    if p['name'] not in ('MATERIAL_ESSENCE','TASKMATTER_ESSENCE','TASKNORMALMATTER_ESSENCE'):continue
    fields,types=layouts[p['index']];offsets={};offset=0
    for field,kind in zip(fields,types):
        size=int(kind.split(':')[1]) if ':' in kind else (8 if kind in ('int64','double') else 4)
        offsets[field]=(offset,size);offset+=size
    if offset!=p['data_size']:raise ValueError('Layout não confere: '+p['name'])
    cursor=info['data_offset']
    for item_id,size in entries:
        raw=decompress_record(data[cursor:cursor+size],p['data_size']);cursor+=size
        if struct.unpack_from('<I',raw)[0]!=item_id:raise ValueError('ID inconsistente')
        a,b=offsets['Name'];name=raw[a:a+b].decode('utf-16le').split('\0',1)[0]
        if name not in wanted:continue
        a,b=offsets['file_icon'];icon=raw[a:a+b].split(b'\0',1)[0].decode('cp936')
        found=positions.get(normalize(icon),[])
        matches.append(dict(item_id=item_id,name=name,list=p['name'],file_icon=icon,
            atlas_matches=[dict(index=i,row=i//cols,column=i%cols,x=(i%cols)*cell_w,y=(i//cols)*cell_h,
                                width=cell_w,height=cell_h) for i in found]))
output=root/'evidencias/icones/mapeamento-materiais.json'
if output.exists():raise FileExistsError(output)
output.parent.mkdir(parents=True,exist_ok=True)
result=dict(elements=str(elements),elements_sha256=hashlib.sha256(data).hexdigest(),header=header,
    atlas=str(atlas/'iconlist_ivtrm.dds'),index_encoding='cp936',cell_width=cell_w,cell_height=cell_h,
    rows=rows,columns=cols,matches=matches,
    unmatched_expected_names=sorted({m['expectedOfferName'] for m in catalog['materials'] if m['expectedOfferName']}
                                  -{m['name'] for m in matches}))
output.write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(result,ensure_ascii=True,indent=2))
