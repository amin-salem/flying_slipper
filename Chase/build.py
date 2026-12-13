import gzip
from pathlib import Path as P
import subprocess,base64,json,tempfile
base=P(__file__).resolve().parent
assets=base.parent/'assets'
art=base.parent/'Art'
import struct
def encode(data):
    return subprocess.check_output(['convert','-','-quality','90','jpg:-'],input=data)
def pack(data):
    # Repack the embedded texture. Keep all geometry, skins and curves unchanged.
    n=struct.unpack_from('<I',data,12)[0]
    meta=json.loads(data[20:20+n])
    buf=data[n+28:]
    image=meta['images'][0]
    view=meta['bufferViews'][image['bufferView']]
    a=view['byteOffset']
    b=a+(view['byteLength']+3)//4*4
    jpg=encode(buf[a:a+view['byteLength']])
    image['mimeType']='image/jpeg'
    view['byteLength']=len(jpg)
    buf2=buf[:a]+jpg+b'\0'*(-len(jpg)%4)+buf[b:]
    for v in meta['bufferViews']:
        if v.get('byteOffset',0)>=b:v['byteOffset']+=len(buf2)-len(buf)
    meta['buffers'][0]['byteLength']=len(buf2)
    js=json.dumps(meta,separators=(',',':')).encode()
    js+=b' '*(-len(js)%4)
    return struct.pack('<4sIIII',b'glTF',2,28+len(js)+len(buf2),len(js),0x4E4F534A)+js+struct.pack('<II',len(buf2),0x004E4942)+buf2
def url(path,mime):
    data=path.read_bytes() if path.exists() else gzip.decompress(P(str(path)+'.gz').read_bytes())
    if path.name in ('Mum.glb','Dad.glb'):data=pack(data)
    if path.suffix=='.png':data=encode(data);mime='image/jpeg'
    return 'data:'+mime+';base64,'+base64.b64encode(data).decode()
# Share the approved street generator while leaving its standalone review intact.
scene=(art/'Alley/alley.js').read_text()
def before(marker):
    return scene[:scene.index(marker)]
src=before('for (let i = 0; i < 5; i++)\n  place(tokens')+scene[scene.index('function shadow('):scene.index('shadow(tokens,')]
src=src.replace('preserveDrawingBuffer: true','preserveDrawingBuffer: false').replace('2048, 2048','1024, 1024')
# Repeat 8 houses and 23 paving rows every 64 metres.
src=src[:src.index('start(street, "Courtyard wall"')]+src[src.index('plain.onBeforeCompile'):]
src=src.replace('j < 9; j++','j < 8; j++').replace('i = -2; i < 26','i = 0; i < 23').replace('1.4 - i * 2.8','-(i+.5)*64/23').replace('2.8,\n      1,','64/23,\n      1,').replace('i = -4; i < 69','i = 0; i < 64')
src+='\n'+(base/'chase.js').read_text()
with tempfile.TemporaryDirectory() as tmp:
    out=P(tmp)/'bundle.js'
    subprocess.run(['esbuild','--bundle','--format=esm','--minify','--outfile='+str(out)],cwd=base,input=src.encode(),check=True)
    js=out.read_text()
for key,path in [('ATLAS','Alley/materials.png'),('SKY','Alley/sky.png'),('ALI','Ali/Ali.glb'),('SLIPPER','Family/Slipper.glb'),('MUM','Family/Mum.glb'),('DAD','Family/Dad.glb')]:
    assert '"'+key+'"' in js
    js=js.replace('"'+key+'"',json.dumps(url(art/path,'image/png' if path.endswith('png') else 'model/gltf-binary')))
audio={p.stem:url(p,'audio/ogg') for p in assets.glob('*/*.ogg')}
page=(base/'page.html').read_text().replace('FONTDATA',url(assets/'fonts/Vazirmatn-Black.ttf','font/ttf')).replace('CLIPS',json.dumps(audio)).replace('BUNDLE',js)
(base/'Flying-Slipper-Chase.html').write_text(page+'\n<!--'+(art/'Ali/THREE-LICENSE').read_text()+(assets/'fonts/OFL.txt').read_text()+'-->')
