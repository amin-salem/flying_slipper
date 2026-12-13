from pathlib import Path
src=Path('../Flying-Slipper-Chase.html').read_text()
assert src.count('id="start"')==1
src=src.replace('<button id="start"', '''<button id="feedback" hidden style="display:block;margin:0 auto 12px;font-size:4cqw">کپی برای بازخورد</button><button id="start"''')
src=src.replace('<button id="feedback"', '<button id="vibrate" style="margin-bottom:6px;min-height:36px;font-size:3.8cqw">لرزش روشن</button><button id="feedback"')
src=src.replace('</body>', '').replace('</html>', '''<script>
const el = id=>document.getElementById(id);
window.pauseChase = ()=>{
 if(!el('panel').hidden)return false;
 el('pause').click();return true;
};
const haptic=el('vibrate');
const updateHaptics=()=>haptic.textContent=localStorage.getItem('alleyRush.haptics')==='off'?'لرزش خاموش':'لرزش روشن';
updateHaptics();
haptic.onclick=()=>{localStorage.setItem('alleyRush.haptics',localStorage.getItem('alleyRush.haptics')==='off'?'on':'off');updateHaptics()};
const feedback=el('feedback');
new MutationObserver(()=>{
 feedback.hidden=!el('loading')&&el('home').hidden;
 feedback.textContent='کپی برای بازخورد';
}).observe(el('panel'),{attributes:true,attributeFilter:['hidden']});
feedback.onclick=async()=>{
 const report=['دمپایی پرنده ۰.۷.۱',el('distance').textContent,el('gold').textContent+' سکه',el('score').textContent+' امتیاز',el('quality').textContent,'سرعت علی، کنترل و روان بودن بازی — '].join(' · ');
 try{
  await navigator.clipboard.writeText(report);
  feedback.textContent='کپی شد ✓';
 }catch{
  const area=document.createElement('textarea');
  area.value=report;feedback.parentElement.append(area);area.select();
  const ok=document.execCommand('copy');
  if(ok){area.remove();feedback.textContent='کپی شد ✓'}
  else feedback.textContent='متن را کپی کن';
 }
};
setTimeout(()=>{
 const loading=el('loading');
 if(loading)loading.textContent='بازی اجرا نشد. Android System WebView را به‌روز کن و دوباره امتحان کن.';
},25000);
</script></html>''')
Path('out/assets/game.html').write_text(src)
