from pathlib import Path as P
from base64 import b64encode
import json
a=P('../assets')
enc=lambda p:b64encode(p.read_bytes()).decode()
s=P('page.html').read_text().replace('FONTDATA','data:font/ttf;base64,'+enc(a/'fonts/Vazirmatn-Black.ttf')).replace('CLIPS',json.dumps({p.stem:'data:audio/ogg;base64,'+enc(p) for p in a.glob('*/*.ogg')})).replace('THREEJS',P('three.min.js').read_text()).replace('GAMEJS',P('game.js').read_text())
s+="\n<!--\n"+P("THREE-LICENSE").read_text()+"\n"+(a/"fonts/OFL.txt").read_text()+"\n-->"
P('../../Flying-Slipper-3D-Play.html').write_text(s)
