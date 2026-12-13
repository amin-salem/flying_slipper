"""Smoke test the bundled page directly from the signed APK with Chromium."""
import os
from zipfile import ZipFile
from playwright.sync_api import sync_playwright
with ZipFile('Flying-Slipper-0.7.1.apk') as apk:
    assert apk.testzip() is None
    page = apk.read('assets/game.html')
with sync_playwright() as pw:
    browser = pw.chromium.launch(executable_path=os.getenv('CHROMIUM'),args=['--no-sandbox','--enable-unsafe-swiftshader'])
    p = browser.new_page(viewport={'width':360,'height':800},is_mobile=True,has_touch=True,permissions=['clipboard-write','clipboard-read'])
    errors = []
    p.on('pageerror',lambda e: errors.append(str(e)))
    url = 'https://appassets.androidplatform.net/game.html'
    p.route('**/*',lambda route:route.fulfill(body=page,content_type='text/html; charset=utf-8') if route.request.url==url else route.abort())
    p.goto(url+'#test')
    p.wait_for_function('!!window.trial')
    p.tap('#start')
    p.evaluate('trial.advance(1.3)')
    assert p.evaluate('window.pauseChase()')
    p.tap('#feedback')
    print(p.evaluate('navigator.clipboard.readText()'))
    p.tap('#start')
    p.evaluate('trial.advance(60)')
    assert p.evaluate('trial.state.phase')=='lost'
    p.tap('#feedback')
    assert '۰.۷.۱' in p.evaluate('navigator.clipboard.readText()')
    p.tap('#start')
    assert p.evaluate('trial.state.hp')==3
    assert not errors,errors
    browser.close()
    print('Passed')
