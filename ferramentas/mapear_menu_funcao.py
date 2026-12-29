"""RTTI somente leitura para os tipos dos menus Função; não abre processo do jogo."""
import argparse
import hashlib
import json
from pathlib import Path
import struct

parser = argparse.ArgumentParser()
parser.add_argument('--exe', required=True, type=Path)
parser.add_argument('--output', required=True, type=Path)
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
output = args.output.resolve(); output.relative_to(root)
if output.exists(): raise FileExistsError(output)
data = args.exe.read_bytes()
sha = hashlib.sha256(data).hexdigest()
if sha not in {'1d94b83f312f6c32386e0006d183534d3a687bdc80734d1513c15fef639cd795',
               '64aa608360362ec6db58d03fb35c4ef78ced4d61b4c11c5a046d17ba55373558'}:
    raise ValueError('Hash não validado')
pe = struct.unpack_from('<I', data, 0x3c)[0]
if data[pe:pe+4] != b'PE\0\0' or struct.unpack_from('<H', data, pe+4)[0] != 0x8664:
    raise ValueError('PE AMD64 esperado')
count = struct.unpack_from('<H', data, pe+6)[0]
opt = struct.unpack_from('<H', data, pe+20)[0]
base = struct.unpack_from('<Q', data, pe+24+24)[0]
sections = []
for i in range(count):
    off = pe+24+opt+i*40
    name = data[off:off+8].rstrip(b'\0').decode()
    _, rva, size, raw = struct.unpack_from('<IIII', data, off+8)
    sections.append((name, rva, size, raw))
def to_rva(offset):
    for _, rva, size, raw in sections:
        if raw <= offset < raw+size: return rva+offset-raw
    raise ValueError('Offset fora das seções')
found = []
for type_name in ('.?AVCDlgSystem@@', '.?AVCDlgSystem4@@'):
    name_offset = data.find(type_name.encode()+b'\0')
    if name_offset < 16: raise ValueError('RTTI ausente')
    descriptor_rva = to_rva(name_offset-16)
    matches = []
    for section, rva, size, raw in sections:
        if section != '.rdata': continue
        content = data[raw:raw+size]; cursor = 0
        while (hit := content.find(struct.pack('<I', descriptor_rva), cursor)) >= 0:
            cursor = hit+1
            col = raw+hit-12
            if col < raw: continue
            sig, offset = struct.unpack_from('<II', data, col)
            if sig != 1 or offset != 0: continue
            col_rva = to_rva(col)
            if struct.unpack_from('<I', data, col+20)[0] != col_rva: continue
            pointer = struct.pack('<Q', base+col_rva); start = 0
            while (index := content.find(pointer, start)) >= 0:
                start = index+1
                matches.append(dict(col_rva=hex(col_rva), vtable_rva=hex(rva+index+8)))
    found.append(dict(type=type_name, descriptor_rva=hex(descriptor_rva), matches=matches))
result = dict(sha256=sha, image_base=hex(base), menus=found,
              note='RTTI estático; não comprova visibilidade nem cliques no processo atual.')
output.parent.mkdir(parents=True, exist_ok=True)
output.write_text(json.dumps(result, ensure_ascii=False, indent=2)+'\n', encoding='utf-8')
print(json.dumps(result, ensure_ascii=True, indent=2))
