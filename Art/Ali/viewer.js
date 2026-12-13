import * as T from 'three';
import {GLTFLoader} from 'three/examples/jsm/loaders/GLTFLoader.js';
let sc=new T.Scene(),r=new T.WebGLRenderer({antialias:true,preserveDrawingBuffer:true}),cam=new T.OrthographicCamera(-1,1,1,-1,.1,20)
r.setPixelRatio(1);sc.background=new T.Color(0xfff3e5);document.body.appendChild(r.domElement);cam.position.set(0,.847,5)
sc.add(new T.HemisphereLight(0xfffaff,0xffeee0,1.96))
let d=new T.DirectionalLight(0xfff8ef,1.45);d.position.set(3,5,5);sc.add(d)
let rim=new T.DirectionalLight(0xffdeac,1.63);rim.position.set(-4,3,-4);sc.add(rim)
let floor=new T.Mesh(new T.PlaneGeometry(1.02,.105),new T.ShaderMaterial({transparent:true,vertexShader:'varying vec2 v;void main(){v=uv;gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}',fragmentShader:'varying vec2 v;void main(){gl_FragColor=vec4(.31,.14,.08,.28*exp(-16.*dot(v-.5,v-.5)));}'}))
floor.position.y=.006;sc.add(floor)
let a=0,run=false,spin=false,scale=1,hand=false,slow=false
new GLTFLoader().parse(Uint8Array.from(atob('DATAHERE'),c=>c.charCodeAt(0)).buffer,'',g=>{
 let model=g.scene;window.alimodel=model;sc.add(model);let mix=new T.AnimationMixer(model),act=mix.clipAction(g.animations[0])
 model.traverse(o=>{if(o.isMesh){o.frustumCulled=false;if(o.material.map)o.material.map.anisotropy=8}})
 function resize(){let w=innerWidth,h=innerHeight,extent=Math.max(.96,.56*h/w);cam.left=-extent*w/h;cam.right=-cam.left;cam.top=extent;cam.bottom=-extent;cam.updateProjectionMatrix();r.setSize(w,h)}
 window.onresize=()=>{resize();frame()};resize()
 const wrist=model.getObjectByName('Hand-1'),feet=['Foot1','Foot-1'].map(n=>model.getObjectByName(n))
 const shades=feet.map(()=>{let o=floor.clone();o.material=o.material.clone();sc.add(o);return o})
 const center=new T.Vector3(),v=new T.Vector3()
 function frame(){
  model.rotation.y=a;model.updateMatrixWorld(true)
  feet.forEach((f,i)=>{
   f.getWorldPosition(v);let m=shades[i],strength=T.MathUtils.clamp((.36-v.y)*5,.04,1)
   m.position.set(v.x+.04*Math.sin(a),.008,0)
   m.scale.set((.38+.32*Math.abs(Math.sin(a)))*strength,.64*strength,1)
  })
  if(hand){wrist.getWorldPosition(center);cam.position.x=center.x;cam.position.y=center.y;cam.zoom=Math.min(4.2,cam.right/.21)}
  else{cam.position.x=0;cam.position.y=scale>1?1.31:.847;cam.zoom=scale}
  cam.updateProjectionMatrix();r.render(sc,cam)
 }
 window.detail=b=>{hand=b;frame()}
 window.board=()=>{act.stop();r.setSize(1776,888);cam.left=-.62;cam.right=.62;cam.top=.93;cam.bottom=-.93;cam.updateProjectionMatrix();r.setScissorTest(true);for(let i=0;i<3;i++){r.setViewport(592*i,0,592,888);r.setScissor(592*i,0,592,888);a=i*Math.PI/2;frame()}return r.domElement.toDataURL()}
 window.shot=(ang,t=-1)=>{a=ang*Math.PI/180;spin=false;run=false;act.stop();if(t>=0){act.play();mix.setTime(t)}frame();return r.info.render.triangles}
 let last=0;function loop(t){let dt=Math.min(.05,(t-last)/1000);last=t;if(spin)a+=dt*.68;if(run)mix.update(dt*(slow?.35:1));if(spin||run)frame();requestAnimationFrame(loop)}
 frame();requestAnimationFrame(loop)
 let drag=null;r.domElement.onpointerdown=e=>{drag=e.clientX;spin=false;r.domElement.setPointerCapture(e.pointerId)};r.domElement.onpointermove=e=>{if(drag!==null){a+=(e.clientX-drag)*.011;drag=e.clientX;frame()}};r.domElement.onpointerup=()=>drag=null
 document.querySelectorAll('button').forEach(el=>el.onclick=()=>{let q=el.value;if(q=='slow'){slow=!slow;el.textContent=slow?'1×':'0.35×'}else if(q=='hand'){hand=!hand;scale=1;el.textContent=hand?'Full':'Hand'}else if(q=='spin')spin=!spin;else if(q=='run'){run=!run;run?act.play():act.stop()}else if(q=='zoom'){hand=false;scale=scale===1?2.1:1;cam.zoom=scale;cam.position.y=scale>1?1.31:.847;cam.updateProjectionMatrix()}else{a=+q*Math.PI/180;spin=false}frame()})
},console.error)
