from playwright.sync_api import sync_playwright
from pathlib import Path
import base64
with sync_playwright() as pw:
 b=pw.chromium.launch(executable_path=__import__('os').getenv('CHROMIUM'),args=['--no-sandbox','--enable-unsafe-swiftshader'])
 p=b.new_page(viewport={'width':540,'height':960})
 p.on('pageerror',lambda e: print(e))
 p.on('console',lambda e:print(e.text[:180]) if e.type=='error' else None)
 p.goto(Path('Tehran-Alley.html').resolve().as_uri()+'#frame')
 p.wait_for_function('!!window.frameAt',timeout=60000)
 data=p.evaluate('()=>{frameAt(0);return document.querySelector("canvas").toDataURL().split(",")[1]}')
 Path('Chase.png').write_bytes(base64.b64decode(data))
 p.set_viewport_size({'width':1680,'height':1110})
 items=[('01   /   REFERENCE A','Sunlit arcade','../../docs/3d/A.png'),('02   /   WEBGL','Ali v2 · Live scene capture','Chase.png'),('03   /   REFERENCE B','Golden hour','../../docs/3d/B.png')]
 html="""<style>*{box-sizing:border-box}body{display:flex;gap:12px;padding:18px;margin:0;background:#11262f;font-family:sans-serif;color:white}section{width:540px;overflow:hidden}div{height:960px;overflow:hidden;border-radius:12px}img{height:960px}small{display:block;color:#9eb6bd;font-weight:bold;font-size:17px;letter-spacing:2px;margin:12px 0 7px}b{display:block;font-size:28px;line-height:1.3;margin-bottom:18px}section:nth-child(2) small{color:#ffcb78}</style>"""
 for a,b1,f in items:html+='<section><small>'+a+'</small><b>'+b1+'</b><div><img src="data:image/png;base64,'+base64.b64encode(Path(f).read_bytes()).decode()+'"></div></section>'
 p.set_content(html)
 p.evaluate("Promise.all(Array.from(document.images,x=>x.decode()))")
 p.screenshot(path='Comparison.png')
