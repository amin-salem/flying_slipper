import gzip
from pathlib import Path as P
import subprocess,base64
subprocess.run(['esbuild','viewer.js','--bundle','--format=esm','--minify','--outfile=bundle.tmp'],check=True)
s=P('bundle.tmp').read_text()
for name,f in zip(['MUM','DAD','SHOE','ALI'],['Mum','Dad','Slipper','../Ali/Ali']):
 s=s.replace(name+'DATA',base64.b64encode(P(f+'.glb').read_bytes() if P(f+'.glb').exists() else gzip.decompress(P(f+'.glb.gz').read_bytes())).decode())
P('Family.html').write_text('''<!doctype html><meta charset=utf-8><title>Flying Slipper • Family</title><meta name=viewport content="width=device-width,initial-scale=1"><style>body{margin:0;background:#fff2df;font:15px system-ui;color:#162739;display:grid;grid-template-columns:minmax(0,1fr);grid-template-rows:auto 1fr auto;height:100dvh}header,footer{text-align:center;padding:12px}main{min-height:0;min-width:0;overflow:hidden}canvas{width:100%;height:100%;touch-action:none;cursor:grab}button{background:#fffcf4;border:1px solid #d5bba0;padding:9px 13px;border-radius:22px;font:bold 14px system-ui;margin:2px;cursor:pointer;color:inherit}button.on{background:#116064;color:white;border-color:#116064}footer{font-size:13px}#load{position:absolute;inset:50% 0;text-align:center}</style><header><button class=on data-tab>Family</button><button data-tab>Mum</button><button data-tab>Dad</button><button data-tab>Slipper</button></header><main><div id=load>Loading…</div></main><footer><button>Pause</button><button>Rotate</button>　Drag to turn</footer><script type=module>'''+s+'</script><!--'+P('../Ali/THREE-LICENSE').read_text()+'-->')
