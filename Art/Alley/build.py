import subprocess,pathlib,base64
P=pathlib.Path
subprocess.run(['esbuild','alley.js','--bundle','--format=esm','--minify','--outfile=bundle.tmp'],check=True)
s=P('bundle.tmp').read_text()
for k,f,t in [('ATLAS','materials.png','image/png'),('SKY','sky.png','image/png'),('ALI','../Ali/Ali.glb','model/gltf-binary')]:
 s=s.replace('"'+k+'"','"data:'+t+';base64,'+base64.b64encode(P(f).read_bytes()).decode()+'"')
P('Tehran-Alley.html').write_text(P('index.html').read_text().replace('CODE',s)+'<!--'+P('../Ali/THREE-LICENSE').read_text()+'-->')
