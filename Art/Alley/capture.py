from pathlib import Path
Path('frames').mkdir(exist_ok=True)
from playwright.sync_api import sync_playwright
from pathlib import Path
import base64
with sync_playwright() as pw:
 b=pw.chromium.launch(executable_path=__import__('os').getenv('CHROMIUM'),args=['--no-sandbox','--enable-unsafe-swiftshader'])
 p=b.new_page(viewport={'width':405,'height':720})
 p.on('pageerror',lambda e: print(e))
 p.on('console',lambda e:print(e.text[:180]) if e.type=='error' else None)
 p.goto(Path('Tehran-Alley.html').resolve().as_uri()+'#frame')
 p.wait_for_function('!!window.frameAt',timeout=60000)
 for i in range(144):
  args=[i*.075,0,0] if i<72 else [16+(i-72)*.075,2,0] if i<108 else [36+(i-108)*.075,0,0]
  data=p.evaluate('args=>{frameAt(...args);return document.querySelector("canvas").toDataURL("image/jpeg",.965).split(",")[1]}',args)
  Path('frames/%03d.jpg'%i).write_bytes(base64.b64decode(data))
