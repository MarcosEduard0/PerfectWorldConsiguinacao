"""Recorta os ícones originais autorizados, preservando pixels e transparência."""
import hashlib
import json
from pathlib import Path
from PIL import Image

root=Path(__file__).resolve().parents[1]
mapping=json.loads((root/'evidencias/icones/mapeamento-materiais.json').read_text(encoding='utf-8'))
app=root/'dotnet/CotacaoForja'
assets=app/'Assets/Items';assets.mkdir(parents=True,exist_ok=True)
atlas=Image.open(mapping['atlas']).convert('RGBA')
manifest=[]
for item in mapping['matches']:
    if len(item['atlas_matches'])!=1:raise ValueError('Ícone ambíguo: '+item['name'])
    pos=item['atlas_matches'][0];x,y,w,h=(pos[k] for k in ('x','y','width','height'))
    crop=atlas.crop((x,y,x+w,y+h))
    target=assets/f"{item['item_id']}.png"
    if target.exists():raise FileExistsError(target)
    crop.save(target)
    with Image.open(target) as check:
        if check.convert('RGBA').tobytes()!=crop.tobytes():raise ValueError('Pixels divergentes')
    manifest.append(dict(item_id=item['item_id'],name=item['name'],file_icon=item['file_icon'],
        atlas_rectangle=pos,png=target.name,pixel_sha256=hashlib.sha256(crop.tobytes()).hexdigest()))
(assets/'manifest.json').write_text(json.dumps(dict(atlas_sha256=hashlib.sha256(Path(mapping['atlas']).read_bytes()).hexdigest(),
    elements_sha256=mapping['elements_sha256'],items=manifest),ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
dictionary=['<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"',
            '                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">']
for item in manifest:
    dictionary.append(f'    <BitmapImage x:Key="ItemIcon{item["item_id"]}" UriSource="/CotacaoForja;component/Assets/Items/{item["png"]}" CacheOption="OnLoad" />')
dictionary.append('</ResourceDictionary>')
(app/'Themes/MaterialIcons.xaml').write_text('\n'.join(dictionary)+'\n',encoding='utf-8')
catalog_path=app/'Data/receitas.json';catalog=json.loads(catalog_path.read_text(encoding='utf-8'))
by_name={item['name']:item for item in manifest}
used=[]
for material in catalog['materials']:
    item=by_name.get(material['name']) or by_name.get(material['expectedOfferName'])
    if item:
        material['iconKey']='ItemIcon'+str(item['item_id'])
        used.append(dict(material_id=material['id'],item_id=item['item_id'],name=item['name']))
catalog_path.write_text(json.dumps(catalog,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(dict(exported=len(manifest),assigned=used),ensure_ascii=True,indent=2))
