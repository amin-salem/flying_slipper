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
 data=p.evaluate('exportStreet()')
 Path('Tehran.glb').write_bytes(base64.b64decode(data))
