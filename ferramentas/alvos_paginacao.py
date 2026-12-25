"""Seleciona limites .pdata para métodos observados da loja; não executa o cliente."""
import bisect
import json
from pathlib import Path
import pefile

root=Path(__file__).resolve().parents[1]
capture=json.loads((root/'evidencias/paginacao/antes.json').read_text(encoding='utf-8'))
pe=pefile.PE(capture['identity']['image_path'],fast_load=True)
pe.parse_data_directories(directories=[3])
base=pe.OPTIONAL_HEADER.ImageBase
records=sorted((r.struct.BeginAddress,r.struct.EndAddress,r.struct.UnwindData) for r in pe.DIRECTORY_ENTRY_EXCEPTION)
starts=[r[0] for r in records];chosen={};reasons=[]
for provider in capture['providers']:
    for method in provider['methods']:
        va=int(method,16);index=bisect.bisect_right(starts,va-base)-1
        if index<0:continue
        start,end,unwind=records[index]
        if not start<=va-base<end:continue
        chosen[base+start]=(base+end,base+unwind)
        reasons.append(dict(method=method,entry=hex(base+start),end=hex(base+end),provider=provider['vtable']))
folder=root/'investigacao/ghidra'
for name,data in [('alvos-paginacao.tsv','\n'.join(f'{a:x}\t{b:x}\t{u:x}' for a,(b,u) in sorted(chosen.items()))+'\n'),
                  ('alvos-paginacao.txt','\n'.join(f'{a:x}' for a in sorted(chosen))+'\n')]:
    target=folder/name
    if target.exists():raise FileExistsError(target)
    target.write_text(data,encoding='ascii')
(root/'evidencias/paginacao/alvos-justificados.json').write_text(json.dumps(reasons,ensure_ascii=False,indent=2),encoding='utf-8')
print('Funções justificadas:',len(chosen))
