"""Captura a identidade e a janela selecionada; não envia entrada ao jogo."""
import argparse
from datetime import datetime, timezone
import json
from pathlib import Path
from cliente_leitura import Reader, window_info, u

def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('--pid',type=int,required=True)
    parser.add_argument('--hwnd',type=int,required=True)
    parser.add_argument('--output',type=Path,required=True)
    args=parser.parse_args()
    root=Path(__file__).resolve().parents[1]
    output=args.output.resolve(); output.relative_to(root)
    if output.exists() or output.with_suffix('.png').exists(): raise FileExistsError(output)
    output.parent.mkdir(parents=True,exist_ok=True)
    u.SetProcessDPIAware()
    with Reader(args.pid) as reader:
        result=reader.identity()
        result.update(captured_utc=datetime.now(timezone.utc).isoformat(),window=window_info(args.hwnd,args.pid),
                      mechanism='OpenProcess(0x1010) + ReadProcessMemory; sem entrada, escrita ou chamada remota.')
        # Apenas janela do jogo; evita capturar outras áreas do desktop.
        if not result['window']['minimized']:
            from PIL import ImageGrab
            screenshot=output.with_suffix('.png')
            ImageGrab.grab(bbox=tuple(result['window']['rect']),all_screens=True).save(screenshot)
            result['screenshot']=str(screenshot.relative_to(root))
        output.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
        print(json.dumps(result,ensure_ascii=False,indent=2))

if __name__=='__main__': main()
