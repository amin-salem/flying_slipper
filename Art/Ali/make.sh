set -eu
esbuild viewer.js --bundle --minify --outfile=ali.bundle.js
python - <<'PY'
import base64,pathlib
pathlib.Path('Ali-Run.html').write_text("""<!doctype html><meta charset=utf-8><meta name=viewport content="width=device-width,initial-scale=1"><title>Ali • 3D study</title><style>body{margin:0;overflow:hidden}canvas{touch-action:none;cursor:grab}nav{position:fixed;bottom:0;width:100%;text-align:center}button{border:none;background:#242239;color:white;border-radius:20px;padding:6px 7px;margin:2px;cursor:pointer}button:hover{background:#bc480e}</style><nav>"""+''.join('<button value="'+k+'">'+v+'</button>' for k,v in zip('0 90 180 spin run hand slow'.split(),'Front Side Back Rotate Run Hand 0.35×'.split()))+'</nav><script>'+open('ali.bundle.js').read().replace('DATAHERE',base64.b64encode(open('Ali.glb','rb').read()).decode())+'</script>'+"<!--"+open("THREE-LICENSE").read()+"-->")
PY
