from playwright.sync_api import sync_playwright
from pathlib import Path
with sync_playwright() as pw:
 b=pw.chromium.launch(executable_path=__import__('os').getenv('CHROMIUM'),args=['--no-sandbox','--enable-unsafe-swiftshader'])
 p=b.new_page(viewport={'width':405,'height':720})
 p.on('pageerror',lambda e: print(e))
 p.goto(Path('../../Flying-Slipper-3D-Play.html').resolve().as_uri())
 print(p.evaluate("""()=>{
 muted=true; start();move('ArrowRight');update(.05);if(x<=0)throw Error('lane')
 toggle();if(mode!='pause')throw Error('pause');toggle()
 move('ArrowUp');update(.1);if(!jump)throw Error('jump');move('ArrowDown');if(!slide||jump)throw Error('slide')
 start();for(let i=0;i<5000&&mode==='run';i++)update(.025)
 if(mode!=='result'||hp!==0)throw Error('loss')
 bottom.querySelector('button').click()
 for(let i=0;i<5000&&mode==='run';i++){
 let a=items.find(a=>!a.checked&&a.d>dist&&!['shield','magnet','coin'].includes(a.k))
 if(a&&a.d-dist<3.6){if(a.k==='laundry')move('ArrowDown');else if(a.attack!=='high'&&(a.attack||a.l===0)&&!jump)move('ArrowUp')}
 update(.025)
 }
 if(hp!==3||dist<780||mode!=='result')throw Error('finish '+hp+' '+dist)
 return [mode,dist,hp,coins,points(),elapsed]}"""))
