import { Run, width, block, clamp, section } from "./course.mjs";
const fa = (n) => String(n).replace(/\d/g, (c) => "۰۱۲۳۴۵۶۷۸۹"[+c]);
const storeKey = "alleyRush.";
function read(k) {
  try {
    return localStorage.getItem(storeKey + k);
  } catch {}
}
function save(k, v) {
  try {
    localStorage.setItem(storeKey + k, v);
  } catch {}
}
let best = +read("best") || 0,
  silent = read("silent") === "true",
  lite = read("lite") === "true";
const music = new Audio(clips.chase);
music.loop = true;
music.volume = 0.23;
function effect(name) {
  if ((name === "hit" || name === "nearmiss") && read("haptics") !== "off")
    window.Playtest?.pulse();
  if (silent || !clips[name]) return;
  const sound = new Audio(clips[name]);
  sound.volume = 0.55;
  sound.play().catch(() => {});
}
let game = new Run(effect),
  drag = null,
  clock = 0,
  previous = 0;
import { RoundedBoxGeometry } from "three/examples/jsm/geometries/RoundedBoxGeometry.js";
const [mum, dad, slideModel] = await Promise.all(
  ["MUM", "DAD", "SLIPPER"].map((url) => new GLTFLoader().loadAsync(url)),
);
const remote = new T.Group();
function button(x, y, z, w, h, d, c) {
  place(
    remote,
    new T.Mesh(
      new RoundedBoxGeometry(w, h, d, 2, 0.006),
      new T.MeshStandardMaterial({ color: c }),
    ),
    x,
    y,
    z,
  );
}
button(0, 0, 0, 0.105, 0.29, 0.05, 0x18263b);
for (let i = 0; i < 6; i++)
  for (let j = -1; j < 2; j++)
    button(
      j * 0.025,
      0.112 - i * 0.031,
      0.028,
      0.018,
      0.016,
      0.009,
      i === 0 ? 0xff4029 : 0xe9eff5,
    );
const parents = [mum, dad].map(({ scene: root, animations }, i) => {
  scene.add(root);
  const mixer = new T.AnimationMixer(root);
  mixer.clipAction(animations[0]).play();
  const hand = root.getObjectByName(i ? "Hand1" : "Hand-1");
  const prop = i ? remote : slideModel.scene;
  // Bind once in the rest pose so every subsequent frame follows the wrist.
  root.updateMatrixWorld(true);
  hand.getWorldPosition(prop.position);
  prop.position.add(V(i ? 0.035 : -0.035, -0.086, 0.072));
  prop.rotation.set(i ? -0.22 : 1.42, 0, i ? -0.19 : -0.25, "ZXY");
  prop.scale.setScalar(i ? 1.12 : 1.29);
  hand.attach(prop);
  mixer.setTime(1.2);
  root.updateMatrixWorld(true);
  prop.quaternion
    .copy(hand.getWorldQuaternion(new T.Quaternion()).invert())
    .multiply(
      new T.Quaternion().setFromEuler(
        new T.Euler(i ? -0.1 : 1.32, i ? 0.14 : -0.15, i ? -0.38 : 0.54, "ZXY"),
      ),
    );
  root.traverse((o) => {
    if (o.isMesh) {
      o.castShadow = true;
      o.frustumCulled = false;
    }
  });
  const shot = prop.clone();
  scene.add(shot);
  return {
    root,
    hand,
    mixer,
    prop,
    shot,
    shade: shadow(scene, 0, 0.008, 0, 1.8, 0.98),
  };
});
// Reset procedural offsets before sampling the original gesture. Constant
// channels in Three's mixer can otherwise keep the previous frame's offset.
for (const p of parents) {
  p.bones = {};
  p.root.traverse((b) => {
    if (b.isBone) p.bones[b.name] = { b, q: b.quaternion.clone() };
  });
}
function animateParent(p, timing, phase, effort) {
  const list = Object.values(p.bones);
  for (const { b, q } of list) b.quaternion.copy(q);
  p.mixer.setTime(timing);
  for (const { b, q } of list) q.copy(b.quaternion);
  if (!effort) return;
  // Flex in actor space because the rest axes differ for each limb.
  const inv = new T.Quaternion(),
    turn = new T.Quaternion();
  function pitch(name, angle) {
    const b = p.bones[name].b;
    b.parent.getWorldQuaternion(inv).invert().multiply(p.root.quaternion);
    turn.setFromAxisAngle(V(1, 0, 0).applyQuaternion(inv), angle);
    b.quaternion.premultiply(turn);
  }
  pitch("Chest", 0.16 + 0.04 * cos(phase * 2));
  pitch("Head", -0.08);
  for (const s of [-1, 1]) {
    const swing = s * sin(phase),
      recovery = max(0, s * cos(phase));
    pitch("Leg" + s, -0.45 * swing - 0.13);
    pitch("Shin" + s, 0.15 + 0.72 * recovery);
    pitch("Foot" + s, -0.09 - 0.25 * recovery);
    pitch("Arm" + s, (0.46 * swing + 0.09) * effort);
    pitch("Elbow" + s, -0.72 * effort);
  }
}
function family(home, t) {
  parents.forEach((p, i) => {
    const { root, shade, prop, shot } = p;
    const side = i ? -1 : 1;
    const evt = game.throws.find(([z, k, id]) => id === i && z >= game.d - 3);
    const eta = evt ? (evt[0] - game.d) / game.speed : 100;
    const pace = game.pace * 2 * PI + i * 1.35;
    const gap = game.gap + i * 0.22;
    const visible = game.pursuit > 0;
    root.visible = shade.visible = home || visible;
    shot.visible = false;
    if (!home && !visible && eta > 0.62) return;
    const x = game.follow * 0.74 + side * (0.91 + 0.045 * sin(pace));
    root.position.set(
      home ? side * 0.89 : x,
      home ? 0 : 0.066 * sin(pace) ** 2,
      home ? -1.28 : -game.d + gap,
    );
    root.rotation.set(
      0,
      home ? -side * 0.24 : PI - 0.19 * (game.x - x),
      home ? 0 : 0.034 * sin(pace),
      "YXZ",
    );
    shade.position.set(x, 0.008, root.position.z);
    if (home) shade.position.x = root.position.x;
    const windup = clamp((1.38 - eta) / 0.76) * clamp((eta + 0.27) / 0.6);
    const timing = home ? 1.13 + 0.14 * sin(t * 2 + i) : 0.12 + windup * 1.13;
    animateParent(p, timing, pace, home ? 0 : 1 - 0.88 * windup);
    prop.visible = home || eta > 0.62 || eta < -0.18;
    if (home || eta > 0.62 || eta < -0.18) return;
    const u = (0.62 - eta) / 0.62;
    prop.getWorldPosition(shot.position);
    shot.visible = true;
    // Behind-camera throws enter along the lower edge after the escape.
    shot.position.lerp(V(game.x, evt[1] === "high" ? 2.03 : 0.31, -game.d), u);
    shot.position.y += sin(PI * u) * 0.38;
    shot.position.z -= max(0, u - 1) * 6;
    shot.scale.setScalar((i ? 1.12 : 1.29) * (1 + u * 0.58));
    prop.getWorldQuaternion(shot.quaternion);
    shot.rotateZ(PI * 2 * u);
    shot.rotateX(PI * 2 * u);
  });
}
for (const obj of street.children) {
  if (obj.name.startsWith("Plane tree")) obj.scale.y = 1.65;
  if (obj.name === "Overhanging grapevine") obj.position.y += 2;
}
const streets = [street, street.clone(), street.clone()];
scene.add(streets[1], streets[2]);
const glint = new T.MeshBasicMaterial({ color: 0xffe98a });
const pools = Array.from({ length: 3 }, () => {
  const root = group(tokens, "Course");
  const gold = Array.from({ length: 30 }, () => place(root, token.clone()));
  const plants = Array.from({ length: 6 }, () => {
    let holder = group(root, "Planter");
    flower(holder, 0, 0, 0, 1.24);
    shadow(holder, 0, 0.009, 0, 1.3, 0.73);
    return holder;
  });
  start(root, "Carpet");
  box(0x714132, 0, 2.38, 0, 5.9, 0.05, 0.05);
  for (let j = -1; j <= 1; j++) {
    const x = j * 1.53;
    box(j === 0 ? 0xa32a29 : 0x006e7c, x, 1.72, 0, 1.46, 1.32, 0.055);
    for (let s of [-1, 1]) {
      box(0xffcc75, x + s * 0.65, 1.72, 0.032, 0.045, 1.25, 0.012);
      box(0xffcc75, x, 1.72 + s * 0.57, 0.032, 1.32, 0.05, 0.012);
    }
    for (let k = 0; k < 3; k++)
      add(
        new T.BoxGeometry(0.61 - k * 0.18, 0.61 - k * 0.18, 0.012),
        [0xffbd53, 0x172b52, 0xfffcdd][k],
        x,
        1.72,
        0.04 + k * 0.014,
        0,
        0,
        PI / 4,
      );
    for (let n = 0; n < 16; n++)
      box(0xffdf9a, x - 0.67 + n * 0.09, 1.02, 0, 0.024, 0.1, 0.02);
  }
  return { root, gold, plants, rug: finish(), id: null };
});
function road(d, t, home) {
  for (let j = 0; j < 3; j++) {
    const i = game.index + j - 1,
      p = pools[j];
    streets[j].position.z = p.root.position.z = -i * block;
    streets[j].visible = j !== 0 || d % block < 10;
    for (const obj of streets[j].children) {
      if (obj.name.startsWith("House") || obj.name.startsWith("Plane tree")) {
        const ahead = i * block - obj.position.z - d;
        obj.visible = ahead >= -10 && ahead <= 47;
      }
    }
    p.root.visible = !home && i >= 0 && streets[j].visible;
    if (!p.root.visible) continue;
    p.rug.visible = d < i * block + 62.18;
    if (p.id !== i) {
      p.id = i;
      const data = section(i);
      data.pots.forEach(([z, l], n) =>
        p.plants[n].position.set(l * width, 0, i * block - z),
      );
      p.rug.position.z = -62;
      data.coins.forEach(([z, l, h], n) => {
        const c = p.gold[n];
        c.position.set(l * width, 0.79 + h, i * block - z);
        c.scale.setScalar(1.24);
        c.userData = { z, h };
      });
    }
    p.gold.forEach((c, n) => {
      const { z, h } = c.userData;
      c.visible = z > d - 0.34 && z < d + 32 && !game.picked.has(z);
      if (c.visible) {
        c.rotation.y = 0.62 * sin(t * 5 + n * 0.58);
        c.position.y = 0.79 + h + 0.046 * sin(t * 5 + n);
      }
    });
  }
}
const sparks = Array.from({ length: 12 }, () =>
  place(scene, new T.Mesh(new T.OctahedronGeometry(0.044), glint)),
);
let burst = -1,
  bx = 0,
  by = 0;
function resize() {
  let w = $("main").clientWidth,
    h = $("main").clientHeight;
  render.setPixelRatio(Math.min(lite ? 1 : 2, (lite ? 370 : 740) / w));
  render.setSize(w, h, false);
  camera.aspect = w / h;
  camera.updateProjectionMatrix();
}
window.onresize = () => {
  resize();
  drawChase();
};
function settings() {
  $("#sound").textContent = silent ? "صدا خاموش" : "صدا روشن";
  $("#quality").textContent = lite ? "کیفیت سبک" : "کیفیت بالا";
  sun.shadow.map?.dispose();
  sun.shadow.map = null;
  sun.shadow.mapSize.setScalar(lite ? 512 : 1024);
  resize();
}
settings();
$("#sound").onclick = () => {
  silent = !silent;
  save("silent", silent);
  settings();
  effect("click");
};
$("#quality").onclick = () => {
  lite = !lite;
  save("lite", lite);
  settings();
  drawChase();
};
function panel() {
  drag = null;
  const state = game.phase,
    playing = state === "run",
    paused = state === "pause",
    home = state === "ready";
  $("#panel").hidden = playing;
  $("nav").hidden = $("footer").hidden = !playing;
  $("#home").hidden = home;
  if (playing) {
    if (!silent) music.play().catch(() => {});
    return;
  }
  music.pause();
  $("#hint").hidden = true;
  if (!paused && !home) {
    best = Math.max(best, game.score);
    save("best", best);
  }
  $("h1").textContent = home
    ? "دمپایی پرنده"
    : paused
      ? "توقف"
      : state === "won"
        ? "رسیدی!"
        : "گرفتت!";
  $("#subtitle").textContent = home
    ? "تهران  •  تعقیب خانوادگی"
    : "امتیاز " +
      fa(game.score) +
      "  •  " +
      fa(game.count) +
      " سکه  •  " +
      fa(game.near) +
      " جاخالی نزدیک";
  $("#guide").textContent = home
    ? "جا‌خالی بده، بپر و از زیر فرش‌ها رد شو"
    : paused
      ? "بالا بکش تا بپری، پایین بکش تا سُر بخوری"
      : "مسافت " + fa(Math.floor(game.d)) + " متر   •   رکورد " + fa(best);
  $("#start").textContent = home ? "شروع" : paused ? "ادامه" : "دوباره";
}
function reset() {
  game = new Run(effect);
  burst = -1;
  music.currentTime = 0;
  panel();
}
function begin() {
  if (game.phase === "run") return;
  if (game.phase !== "pause") reset();
  game.phase = "run";
  previous = performance.now();
  panel();
  effect("click");
}
function pause() {
  if (game.phase === "run") {
    game.phase = "pause";
    game.buffer = 0;
    $("#portrait").hidden = true;
    panel();
  }
}
$("#start").onclick = begin;
$("#pause").onclick = pause;
$("#home").onclick = reset;
document.addEventListener("visibilitychange", () => {
  if (document.hidden) pause();
});
window.onkeydown = (e) => {
  if (e.repeat) return;
  if (["KeyP", "Escape"].includes(e.code)) {
    game.phase === "pause" ? begin() : pause();
    return;
  }
  if (e.code === "Space" || e.code === "Enter") {
    e.preventDefault();
    game.phase === "run" ? game.input("up") : begin();
    return;
  }
  if (e.key.startsWith("Arrow")) {
    e.preventDefault();
    game.input(e.key.slice(5).toLowerCase());
  }
};
const screen = render.domElement;
screen.onpointerdown = (e) => {
  if (!e.isPrimary || game.phase !== "run") return;
  drag = [e.clientX, e.clientY];
  screen.setPointerCapture(e.pointerId);
};
function swipe(e, release) {
  if (!drag || !e.isPrimary) return;
  let dx = e.clientX - drag[0],
    dy = e.clientY - drag[1];
  if (max(abs(dx), abs(dy)) >= max(12, screen.clientWidth * 0.043))
    game.input(
      abs(dx) > abs(dy) ? (dx < 0 ? "left" : "right") : dy < 0 ? "up" : "down",
    );
  else if (release) game.input("up");
  else return;
  drag = null;
}
screen.onpointermove = (e) => swipe(e, false);
screen.onpointerup = (e) => swipe(e, true);
screen.onpointercancel = () => (drag = null);
// A second camera follows the actual wrist rig during the warning window.
const closeUp = new T.OrthographicCamera(-0.97, 0.97, 0.78, -0.78, 0.05, 6);
const warm = new T.Color(0xffdf98);
scene.children
  .filter((o) => o.isLight)
  .forEach((o) => {
    o.layers.enable(1);
    o.layers.enable(2);
  });
parents.forEach(({ root }, i) => root.traverse((o) => o.layers.enable(1 + i)));
function cue() {
  const show =
    game.phase === "run" &&
    game.pursuit > 0.64 &&
    game.eta < 1.38 &&
    game.eta > 0.48;
  const frame = $("#portrait");
  frame.hidden = !show;
  if (!show) return;
  const i = game.next[2],
    { root } = parents[i];
  const w = screen.clientWidth,
    h = screen.clientHeight;
  const size = Math.round(w * 0.295),
    sh = Math.round(size * 0.8),
    left = Math.round(0.036 * w),
    bottom = h - Math.round(h * 0.103) - sh;
  frame.style.cssText =
    "left:" +
    left +
    "px;bottom:" +
    bottom +
    "px;width:" +
    size +
    "px;height:" +
    sh +
    "px";
  closeUp.layers.set(i + 1);
  closeUp.position
    .set((i ? 1 : -1) * 0.19, 1.66, 3.55)
    .applyQuaternion(root.quaternion)
    .add(root.position);
  closeUp.quaternion.copy(root.quaternion);
  const bg = scene.background;
  scene.background = warm;
  render.shadowMap.autoUpdate = false;
  render.setScissorTest(true);
  render.setScissor(left, bottom, size, sh);
  render.setViewport(left, bottom, size, sh);
  render.render(scene, closeUp);
  render.setScissorTest(false);
  render.setViewport(0, 0, w, h);
  render.shadowMap.autoUpdate = true;
  scene.background = bg;
}

function aimJoint(bone, from, to) {
  const world = bone.getWorldQuaternion(new T.Quaternion());
  const parent = bone.parent.getWorldQuaternion(new T.Quaternion());
  const delta = new T.Quaternion().setFromUnitVectors(
    from.normalize(),
    to.normalize(),
  );
  bone.quaternion.copy(parent.invert().multiply(delta).multiply(world));
}
function plant(sign, blend) {
  const offset = ((game.stride * 1.5 + (sign < 0 ? 0.5 : 0)) % 1) - 0.17;
  const weight = blend * (1 - T.MathUtils.smoothstep(abs(offset), 0.044, 0.15));
  if (weight <= 0) return;
  const hip = ali.getObjectByName("Leg" + sign),
    knee = ali.getObjectByName("Calf" + sign),
    foot = ali.getObjectByName("Foot" + sign);
  const pos = (b) => b.getWorldPosition(new T.Vector3());
  const top = pos(hip),
    mid = pos(knee),
    target = pos(foot);
  const a = mid.distanceTo(top),
    b = target.distanceTo(mid);
  target.z -=
    weight *
    T.MathUtils.clamp(
      (1.2 - game.speed / ((1.38 + game.speed * 0.076) * 1.5)) * offset,
      -0.095,
      0.095,
    );
  const axis = target.clone().sub(top);
  const d = T.MathUtils.clamp(
    axis.length(),
    abs(a - b) + 0.0001,
    a + b - 0.0001,
  );
  axis.normalize();
  const bend = mid.clone().sub(top).projectOnPlane(axis);
  if (bend.lengthSq() < 1e-8) return;
  const along = (a * a + d * d - b * b) / (2 * d);
  const goal = axis
    .multiplyScalar(along)
    .addScaledVector(
      bend.normalize(),
      Math.sqrt(max(0, a * a - along * along)),
    );
  const orientation = foot.getWorldQuaternion(new T.Quaternion());
  aimJoint(hip, mid.sub(top), goal);
  const joint = pos(knee);
  aimJoint(knee, pos(foot).sub(joint), target.sub(joint));
  foot.quaternion.copy(
    knee.getWorldQuaternion(new T.Quaternion()).invert().multiply(orientation),
  );
}
function drawChase() {
  let { x, y, d, time, phase, eta, next } = game,
    z = -d,
    home = phase === "ready",
    t = home ? clock : time;
  const lean = game.lean * 0.1745;
  wind.value = t;
  const crouch = min(1, game.slide / 0.08, (0.78 - game.slide) / 0.08);
  const air = y / 1.5;
  const land = sin((PI * game.land) / 0.14);
  ali.position.set(x, y + 0.28 * crouch, z);
  ali.rotation.set(
    -1.19 * crouch - 0.07 * air,
    home ? 0.14 : PI - lean * 0.55,
    lean,
    "YXZ",
  );
  mix.setTime(home ? 0.122 + 0.022 * sin(t * 3) : game.stride + 0.122);
  if (!home) {
    ali.updateMatrixWorld(true);
    for (const sign of [-1, 1]) plant(sign, (1 - air) * (1 - crouch));
  }
  const rootBone = ali.getObjectByName("Root");
  rootBone.position.y -= land * 0.05;
  for (let s of [-1, 1]) {
    ali.getObjectByName("Leg" + s).rotateX(-air * (s === 1 ? 0.59 : 0.16));
    ali.getObjectByName("Calf" + s).rotateX(air * 0.58);
    ali.getObjectByName("Upper" + s).rotateZ(s * air * 0.36);
  }
  contact.position.set(x, 0.009, z);
  contact.scale.setScalar(1 + y * 0.25);
  sun.position.set(7, 15, z - 9);
  sun.target.position.set(0, 0, z - 6);
  const shake = game.flash * sin(95 * t) * 0.055;
  const chase = home ? 0 : T.MathUtils.smoothstep(game.pursuit, 0, 0.7);
  const ramp = (game.speed - 7.6) / 3.9;
  camera.position.set(
    game.cam * (0.64 + 0.12 * chase) + shake,
    home ? 1.83 : 2.55 + chase * 1.55 + game.camY * 0.18 - land * 0.055,
    z + (home ? 6.3 : 4.66 + chase * 1.95) + max(0, 0.46 / camera.aspect - 1),
  );
  camera.rotation.set(
    home ? -0.045 : -0.142 - 0.123 * chase - game.camY * 0.026,
    0,
    shake * 0.6 - lean * 0.051,
  );
  camera.fov = home ? 48 : 57 + 4 * ramp;
  camera.updateProjectionMatrix();
  backdrop.position.z = camera.position.z - 110;
  road(d, t, home);
  family(home, t);
  let age = time - burst;
  sparks.forEach((p, i) => {
    p.visible = age >= 0 && age < 0.37;
    if (p.visible) {
      p.position.set(
        bx + age * sin(i * 2.4) * 1.6,
        by + age * (1.7 + cos(i * 2.4) * 1.3) - age * age * 3,
        z - 0.1,
      );
      p.scale.setScalar(1 - age / 0.37);
    }
  });
  $("#flash").style.opacity = game.flash * 2;
  if (phase === "run") {
    $("#hp").textContent = "♥".repeat(game.hp) + "♡".repeat(3 - game.hp);
    $("#gold").textContent = fa(game.count);
    $("#distance").textContent = fa(Math.floor(d)) + " متر";
    $("#score").textContent = fa(game.score);
    const carpet = (game.rugs.find((p) => p > d) - d) / game.speed;
    const hint = $("#hint");
    hint.hidden = eta > 1.31 && carpet > 1.18 && d > 7;
    hint.classList.toggle("hot", eta < 0.67 || carpet < 0.6);
    hint.textContent =
      carpet < 1.18
        ? carpet < 0.6
          ? "↓  سُر بخور"
          : "فرش جلوته!"
        : eta > 1.31
          ? "←  تغییر مسیر  →"
          : next[1] === "high"
            ? "روی زمین بمون"
            : eta > 0.67
              ? "آمادهٔ پرش"
              : "↑  بپر";
  }
  if (phase === "run" && game.time - game.lastClose < 0.55 && eta > 1.3) {
    $("#hint").hidden = false;
    $("#hint").textContent = "چه نزدیک!   ۱۵+";
  }
  render.render(scene, camera);
  cue();
}
function advance(dt) {
  if (game.phase === "ready") clock += dt;
  if (game.phase === "run") {
    const n = game.count;
    game.advance(dt);
    if (n !== game.count) {
      burst = game.time;
      bx = game.x;
      by = 0.83 + game.y;
    }
    if (game.phase !== "run") panel();
  }
  drawChase();
}
function tick(now) {
  const dt = max(0, min(0.1, (now - previous) / 1000));
  previous = now;
  if (game.phase === "ready" || game.phase === "run") advance(dt);
  requestAnimationFrame(tick);
}
panel();
drawChase();
$("#loading").remove();
if (location.hash === "#test")
  window.trial = {
    advance,
    visible: () => parents.map((p) => p.root.visible),
    get state() {
      return game;
    },
  };
else requestAnimationFrame(tick);
