import { Run, pots, coins, lift, width, finishLine } from "./course.mjs";
const fa = (n) => String(n).replace(/\d/g, (c) => "۰۱۲۳۴۵۶۷۸۹"[+c]);
const storeKey = "alley60.";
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
  if (silent || !clips[name]) return;
  const sound = new Audio(clips[name]);
  sound.volume = 0.55;
  sound.play().catch(() => {});
}
let game = new Run(effect),
  drag = null,
  clock = 0,
  previous = 0;
const shoe = (await new GLTFLoader().loadAsync("SLIPPER")).scene;
scene.add(shoe);
shoe.scale.setScalar(2.14);
shoe.traverse((o) => {
  if (o.isMesh) o.castShadow = true;
});
const glint = new T.MeshBasicMaterial({ color: 0xffe98a });
const streaks = Array.from({ length: 3 }, () =>
  place(scene, new T.Mesh(new T.SphereGeometry(1, 8, 6), glint)),
);
const trail = coins.map(([z, l]) =>
  place(tokens, token.clone(), width * l, 0.78 + lift(z), -z),
);
for (const [z, l] of pots) {
  flower(tokens, width * l, 0, -z, 1.15);
  shadow(tokens, width * l, 0.009, -z, 1.3, 0.73);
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
    ? "کوچهٔ تهران • ۶۰ متر"
    : "امتیاز " + fa(game.score) + "  •  " + fa(game.count) + " سکه";
  $("#guide").textContent = home
    ? "چپ و راست برای تغییر مسیر، بالا برای پرش"
    : paused
      ? "از روی دمپایی پایین بپر، برای دمپایی بالا نپر"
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
  if (max(abs(dx), abs(dy)) >= 20)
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
function drawChase() {
  let { x, y, d, time, phase, eta, next } = game,
    z = -d,
    home = phase === "ready",
    t = home ? clock : time;
  let lean = (game.lane * width - x) * 0.16;
  wind.value = t;
  ali.position.set(x, y, z);
  ali.rotation.set(
    0.04 * sin((PI * game.jump) / 0.92),
    PI - lean * 0.7,
    lean,
    "YXZ",
  );
  mix.setTime(d / 1.8 + 0.122 + (home ? 0.018 * sin(t * 3) : 0));
  contact.position.set(x, 0.009, z);
  contact.scale.setScalar(1 + y * 0.25);
  sun.position.set(7, 15, z - 9);
  sun.target.position.set(0, 0, z - 6);
  let shake = game.flash * sin(95 * t) * 0.075;
  camera.position.set(
    x * 0.63 + shake,
    2.24 + y * 0.18,
    z + 5.03 + min(0.53, max(0, 0.5 / camera.aspect - 1)),
  );
  camera.rotation.set(-0.087 - y * 0.044, 0, shake * 0.6);
  camera.fov = 49 + d * 0.045;
  camera.updateProjectionMatrix();
  backdrop.position.z = camera.position.z - 110;
  trail.forEach((c, i) => {
    const [p] = coins[i];
    c.visible = p > d - 0.32 && p < d + 19 && !game.picked.has(p);
    c.rotation.y = 0.53 * sin(3 * t + i * 0.55);
    c.position.y = 0.78 + lift(p) + 0.055 * sin(4 * t + i);
  });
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
  const attack = eta <= 1.55,
    high = attack && next[1] === "high";
  const charge = attack ? 1 - eta / 1.55 : 0;
  const side = -1;
  const sx =
    side * (min(0.65, camera.aspect * 1.22) + 0.025 * sin(5 * t)) + x * 0.63;
  shoe.position.set(
    sx * (1 - charge) + x * charge,
    0.76 + 0.1 * sin(6 * t) + charge * ((high ? 2.08 : 0.32) - 0.76),
    z + 1.12 * (1 - charge),
  );
  shoe.rotation.set(
    1.04 + 0.15 * cos(t * 4) + charge * 2 * PI,
    0.24 * sin(t * 4),
    -0.49 + charge * PI * 2,
    "ZXY",
  );
  streaks.forEach((o, i) => {
    o.position.copy(shoe.position);
    o.position.x += side * (0.06 + i * 0.031);
    o.position.z += 0.17 + 0.05 * i;
    o.position.y -= 0.13 + i * 0.04;
    o.scale.set(0.009, 0.009, 0.15 + 0.04 * sin(t * 7 + i));
    o.rotation.y = 0.37 * side;
  });
  $("#flash").style.opacity = game.flash * 2;
  if (phase === "run") {
    $("#hp").textContent = "♥".repeat(game.hp) + "♡".repeat(3 - game.hp);
    $("#gold").textContent = fa(game.count);
    $("#distance").textContent = fa(Math.floor(d)) + " / ۶۰ متر";
    $("#fill").style.width = (d / finishLine) * 100 + "%";
    let hint = $("#hint");
    hint.hidden = !attack && d > 5;
    hint.classList.toggle("hot", attack && eta < 0.73);
    hint.textContent = !attack
      ? "←   از گلدان جاخالی بده   →"
      : high
        ? "نپر! روی زمین بمون"
        : eta > 0.72
          ? "آمادهٔ پرش…"
          : "↑  حالا بپر  ↑";
  }
  render.render(scene, camera);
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
    get state() {
      return game;
    },
  };
else requestAnimationFrame(tick);
