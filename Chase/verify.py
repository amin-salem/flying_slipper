from pathlib import Path
from playwright.sync_api import sync_playwright
import os
with sync_playwright() as pw:
 b=pw.chromium.launch(executable_path=os.getenv('CHROMIUM','/usr/bin/chromium'),args=['--no-sandbox','--enable-unsafe-swiftshader'])
 p=b.new_page(viewport={'width':390,'height':844})
 errors=[]
 p.on('pageerror',lambda e: (print(e,flush=True),errors.append(str(e))))
 p.on('console',lambda e: print(e.text[:180],flush=True) if e.type=='error' else None)
 p.goto(Path('Flying-Slipper-Chase.html').resolve().as_uri()+'#test')
 p.wait_for_function('!!window.trial',timeout=30000)
 def snap(n):p.screenshot(path='/tmp/g%d.png'%n)
 def step(t):return p.evaluate('t=>{trial.advance(t);let r=trial.state;return [r.phase,r.d,r.count,r.hp,r.lane]}',t)
 snap(0)
 p.click('#start');step(.25);snap(1)
 p.mouse.move(160,400);p.mouse.down();p.mouse.move(245,400);p.mouse.up()
 assert step(.3)[4]==1
 p.click('#pause');assert step(1)==step(1)
 p.click('#start');step(3.65);snap(2)
 p.keyboard.press('ArrowUp');step(.43);snap(3)
 assert step(30)[0]=='lost'
 snap(4)
 p.click('#start')
 for d,key in [(0,'Right'),(10.8,'Up'),(13,'Left'),(13.8,'Left'),(23,'Right'),(30,'Right'),(32.7,'Up'),(43,'Left'),(50.6,'Up'),(53,'Left')]:
  p.evaluate('d=>trial.advance(Math.max(0,100*Math.log((245+d)/(245+trial.state.d))))',d)
  p.keyboard.press('Arrow'+key)
 result=step(4);print(result)
 assert result[:4]==['won',60,40,3] and not errors
 snap(5);b.close()
