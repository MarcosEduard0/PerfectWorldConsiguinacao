"""Extrai os oito IDs autorizados usando o utilitário de ícones do workspace.

Somente preparação de recursos; o app utiliza PNGs incorporados e dispensa este script.
"""
import argparse
import hashlib
import importlib.util
import json
from pathlib import Path
from PIL import Image

root = Path(__file__).resolve().parents[1]
parser = argparse.ArgumentParser()
parser.add_argument('--extrator', type=Path, default=root.parent / 'Obter Icones Pw/Icones Itens/extrair_icone.py')
args = parser.parse_args()
spec = importlib.util.spec_from_file_location('extrator_pw', args.extrator)
module = importlib.util.module_from_spec(spec)
spec.loader.exec_module(module)
workspace = root.parents[1]
elements = workspace / 'Codigos PW/elements.data'
surfaces = workspace / 'Codigos PW/sufaces'
assets = root / 'dotnet/CotacaoForja/Assets/Items'
ids = {'milenar': {'peitoral': 59933, 'calca': 59944, 'bota': 59953, 'luva': 59962},
       'sagrado': {'peitoral': 59934, 'calca': 59945, 'bota': 59954, 'luva': 59963}}
manifest = []
atlas_cache = {}
for category, equipment_ids in ids.items():
    for equipment, item_id in equipment_ids.items():
        found = module.buscar_itens(elements, str(item_id))
        if len(found) != 1 or found[0]['id'] != item_id:
            raise ValueError(f'ID ausente/ambíguo: {item_id}')
        item = found[0]
        atlas_path, rectangle = module.localizar_icone(surfaces, item['icone'], 'ivtrm')
        if atlas_path not in atlas_cache:
            atlas_cache[atlas_path] = Image.open(atlas_path).convert('RGBA')
        crop = atlas_cache[atlas_path].crop(rectangle)
        output = assets / f'{item_id}.png'
        if output.exists():
            raise FileExistsError(output)
        crop.save(output)
        with Image.open(output) as check:
            if check.convert('RGBA').tobytes() != crop.tobytes():
                raise ValueError(f'Pixels divergentes: {item_id}')
        manifest.append(dict(category=category, equipment=equipment, **item, atlas=str(atlas_path),
            rectangle=rectangle, pixel_sha256=hashlib.sha256(crop.tobytes()).hexdigest()))
        print(f'{category}/{equipment}: {item_id}', flush=True)
evidence = root / 'evidencias/icones/equipamentos-20261227.json'
if evidence.exists():
    raise FileExistsError(evidence)
evidence.write_text(json.dumps(dict(elements_sha256=hashlib.sha256(elements.read_bytes()).hexdigest(),
    atlases={str(p): hashlib.sha256(p.read_bytes()).hexdigest() for p in atlas_cache}, items=manifest),
    ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
dictionary = root / 'dotnet/CotacaoForja/Themes/MaterialIcons.xaml'
text = dictionary.read_text(encoding='utf-8-sig')
entries = ''.join(f'    <BitmapImage x:Key="ItemIcon{i}" UriSource="/CotacaoForja;component/Assets/Items/{i}.png" CacheOption="OnLoad" />\n'
    for category in ids.values() for i in category.values())
dictionary.write_text(text.replace('</ResourceDictionary>', entries + '</ResourceDictionary>'), encoding='utf-8')
catalog_path = root / 'dotnet/CotacaoForja/Data/receitas.json'
catalog = json.loads(catalog_path.read_text(encoding='utf-8-sig'))
for category in catalog['categories']:
    category['name'] = 'UP 2' if category['id'] == 'milenar' else 'UP 3'
    category['equipmentItemIds'] = ids[category['id']]
catalog_path.write_text(json.dumps(catalog, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
