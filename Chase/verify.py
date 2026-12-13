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
 snap(0); p.click('#start');step(.14);snap(1); assert p.evaluate('trial.visible().every(Boolean)')
 p.mouse.move(160,400);p.mouse.down();p.mouse.move(245,400);p.mouse.up()
 assert step(.25)[4]==1
 p.click('#pause');assert step(1)==step(1)
 p.click('#start')
 def to(d):
  p.evaluate('d=>{const r=trial.state;while(r.d<d&&r.phase==="run")r.advance(1/120);trial.advance(0)}',d)
 to(14);snap(2)
 to(18);p.keyboard.press('ArrowUp');to(20.3);snap(3)
 to(25);p.keyboard.press('ArrowLeft');p.keyboard.press('ArrowLeft')
 to(36);snap(4);p.keyboard.press('ArrowRight');p.keyboard.press('ArrowRight')
 to(47);p.keyboard.press('ArrowLeft');to(59);p.keyboard.press('ArrowDown');to(61);snap(5)
 to(66);snap(6);assert not p.evaluate('trial.visible().some(Boolean)');assert step(0)[3]==3
 step(2);snap(7);assert p.evaluate('trial.visible().every(Boolean)')
 to(96);assert step(.32)[0]=='capture';snap(8);assert step(.73)[0]=='capture';snap(9)
 assert step(100)[0]=='lost'
 p.click('#start');assert step(.1)[3]==3
 assert not errors
 print('passed')
