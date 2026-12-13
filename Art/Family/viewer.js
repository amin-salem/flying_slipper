import * as T from "three";
import { GLTFLoader } from "three/examples/jsm/loaders/GLTFLoader.js";
import { RoundedBoxGeometry } from "three/examples/jsm/geometries/RoundedBoxGeometry.js";
const $ = (s) => document.querySelector(s),
  sc = new T.Scene(),
  r = new T.WebGLRenderer({ antialias: true, preserveDrawingBuffer: true }),
  cam = new T.OrthographicCamera(-1, 1, 1, -1, 0.1, 24);
$("main").appendChild(r.domElement);
cam.position.set(0, 1.12, 6);
sc.background = new T.Color(0xfff2df);
sc.add(new T.HemisphereLight(0xfffcfa, 0xffdbbd, 1.96));
for (let [x, y, z, c, v] of [
  [4, 6, 5, 0xfff5e1, 1.63],
  [-3, 4, -3, 0xffd69a, 2.1],
  [-2, 1, 3, 0xd3ecff, 0.63],
]) {
  let l = new T.DirectionalLight(c, v);
  l.position.set(x, y, z);
  sc.add(l);
}
const loader = new GLTFLoader();
const files = await Promise.all(
  ["MUMDATA", "DADDATA", "SHOEDATA", "ALIDATA"].map((s) =>
    loader.parseAsync(
      Uint8Array.from(atob(s), (c) => c.charCodeAt(0)).buffer,
      "",
    ),
  ),
);
let cast = files.map((f, i) => {
  let root = new T.Group();
  sc.add(root);
  root.add(f.scene);
  f.scene.traverse((o) => {
    if (o.isMesh) {
      o.frustumCulled = false;
      if (o.material.map) o.material.map.anisotropy = 8;
    }
  });
  let mix = new T.AnimationMixer(f.scene);
  if (i < 2) mix.clipAction(f.animations[0]).play();
  let shadow = new T.Mesh(
    new T.PlaneGeometry(1.73, 0.14),
    new T.ShaderMaterial({
      transparent: true,
      vertexShader:
        "varying vec2 v;void main(){v=uv;gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}",
      fragmentShader:
        "varying vec2 v;void main(){gl_FragColor=vec4(.31,.14,.08,.28*exp(-16.*dot(v-.5,v-.5)));}",
    }),
  );
  sc.add(shadow);
  return { root, mix, shadow };
});
let remote = new T.Group();
sc.add(remote);
function key(x, y, z, w, h, d, c) {
  let m = new T.Mesh(
    new RoundedBoxGeometry(w, h, d, 2, Math.min(w, h) * 0.26),
    new T.MeshStandardMaterial({ color: c }),
  );
  m.position.set(x, y, z);
  remote.add(m);
}
key(0, 0, 0, 0.089, 0.235, 0.04, 0x263244);
for (let i = 0; i < 5; i++)
  for (let j = -1; j < 2; j++)
    key(
      0.023 * j,
      0.09 - i * 0.026,
      0.022,
      0.016,
      0.013,
      0.008,
      i === 0 && j === -1 ? 0xff4029 : 0xb8c9cd,
    );
let held = files[2].scene.clone();
sc.add(held);
let mode = 0,
  t = 0,
  yaw = 0,
  playing = true,
  spin = false;
function resize() {
  let w = $("main").clientWidth,
    h = $("main").clientHeight;
  r.setPixelRatio(Math.min(1.6, 1500 / w));
  r.setSize(w, h, false);
}
resize();
window.onresize = resize;
function draw() {
  let a = r.domElement.width / r.domElement.height,
    H = Math.max(
      mode === 3 ? 0.19 : 1.26,
      (mode === 0 ? 2.16 : mode === 3 ? 0.18 : 0.95) / a,
    );
  cam.left = -H * a;
  cam.right = H * a;
  cam.top = H;
  cam.bottom = -H;
  cam.position.y = mode === 3 ? 0.056 : 1.12;
  cam.updateProjectionMatrix();
  cast.forEach(({ root, shadow, mix }, i) => {
    root.visible = mode === 0 ? i !== 2 : mode === i + 1;
    shadow.visible = root.visible && i !== 2;
    root.position.x = mode === 0 ? [-1.28, 1.28, 0, 0][i] : 0;
    root.rotation.y = yaw;
    shadow.position.set(root.position.x, 0.006, 0);
    if (i === 2) {
      root.rotation.set(0.61 + 0.19 * Math.sin(t * 2), yaw + t * 2.0944, 0.25);
      root.position.y = 0.018;
    }
    mix.setTime(t);
    root.updateMatrixWorld(true);
  });
  for (let [i, prop] of [held, remote].entries()) {
    prop.visible = cast[i].root.visible;
    let bone = files[i].scene.getObjectByName(i ? "Hand1" : "Hand-1");
    bone.getWorldPosition(prop.position);
    let R = new T.Quaternion().setFromAxisAngle(new T.Vector3(0, 1, 0), yaw);
    let u = Math.sin(Math.PI * Math.min(1, Math.max(0, (t - 0.3) / 2))) ** 2;
    let phase = Math.min(1, Math.max(0, (t - 0.85) / 1.07)),
      arc = Math.sin(Math.PI * phase);
    let delta = i
      ? new T.Vector3(0.014, 0.02 + 0.11 * u, 0.068)
      : new T.Vector3(
          -0.036 - 0.09 * arc,
          -0.08 + 0.15 * u + 0.38 * arc,
          0.075 + 0.3 * arc,
        );
    prop.position.add(delta.applyQuaternion(R));
    prop.quaternion
      .copy(R)
      .multiply(
        new T.Quaternion().setFromEuler(
          i
            ? new T.Euler(-0.2, 0.3, -0.25)
            : new T.Euler(
                1.38,
                0.2,
                0.3 + u * 0.36 + phase * 2 * Math.PI,
                "ZXY",
              ),
        ),
      );
  }
  r.render(sc, cam);
}
window.pose = (i, tm, angle) => {
  mode = i;
  t = tm;
  yaw = angle;
  spin = playing = false;
  draw();
};
let last = 0;
function loop(now) {
  let dt = Math.min(0.09, (now - last) / 1000);
  last = now;
  if (playing) t = (t + dt) % 3;
  if (spin) yaw += dt * 0.71;
  draw();
  requestAnimationFrame(loop);
}
document.querySelectorAll("button").forEach(
  (b, i) =>
    (b.onclick = () => {
      if (i < 4) {
        mode = i;
        yaw = 0;
        document
          .querySelectorAll("[data-tab]")
          .forEach((x) => x.classList.toggle("on", x === b));
      } else if (i === 4) {
        playing = !playing;
        b.textContent = playing ? "Pause" : "Play";
      } else {
        spin = !spin;
        b.classList.toggle("on", spin);
      }
      draw();
    }),
);
let drag;
r.domElement.onpointerdown = (e) => {
  drag = [e.clientX, yaw];
  spin = false;
  document.querySelector("footer button:last-child").classList.remove("on");
  r.domElement.setPointerCapture(e.pointerId);
};
r.domElement.onpointermove = (e) => {
  if (drag) {
    yaw = drag[1] + (e.clientX - drag[0]) * 0.012;
    draw();
  }
};
r.domElement.onpointercancel = r.domElement.onpointerup = () => (drag = null);
$("#load").remove();
draw();
if (location.hash !== "#still") requestAnimationFrame(loop);
