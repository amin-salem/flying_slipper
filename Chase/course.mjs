export const width = 1.28,
  block = 64;
// Keep one block behind the camera and two in front. Templates have safe
// intervals either side of every mandatory jump or slide.
export function section(i) {
  const d = i * block,
    s = [1, -1, -1, 1, -1, 1, 1, -1][i % 8];
  const gate = i % 3 === 2 ? 0 : s;
  const pots = [
    [11, 0],
    [11, -s],
    [32, s],
    [32, 0],
    [56, -s],
    [56, s],
  ].map(([p, l]) => [d + p, l]);
  const throws = [
    [21, "low", i % 2],
    [43, i % 3 === 1 ? "low" : "high", 1 - (i % 2)],
  ].map(([p, k, a]) => [p + d, k, a]);
  const rugs = [d + 62];
  const coins = [
    [4, s],
    [16, s],
    [28, -s],
    [38, gate],
    [50, 0],
  ].flatMap(([start, l]) =>
    Array.from({ length: 6 }, (_, j) => {
      const z = d + start + j * 1.48;
      let h = 0;
      for (const [p, k] of throws)
        if (k === "low") h = Math.max(h, 1.34 * (1 - ((p - z) / 3.35) ** 2));
      return [z, l, h];
    }),
  );
  return { pots, throws, rugs, coins };
}
export const clamp = (x) => Math.max(0, Math.min(1, x));
export class Run {
  constructor(event = () => {}) {
    Object.assign(this, {
      event,
      d: 0,
      time: 0,
      clean: 0,
      capture: 0,
      hop: 0,
      duck: 0,
      pursuit: 1,
      follow: 0,
      pace: 0,
      x: 0,
      cam: 0,
      camY: 0,
      lean: 0,
      buffer: 0,
      fall: 0,
      near: 0,
      lastClose: -2,
      from: 0,
      lane: 0,
      turn: 1,
      jump: 0,
      y: 0,
      slide: 0,
      land: 0,
      hp: 3,
      count: 0,
      flash: 0,
      inv: 0,
      phase: "ready",
      picked: new Set(),
      dodges: 0,
      warning: -1,
      stride: 0,
      index: -1,
    });
    this.refresh();
  }
  refresh() {
    let i = Math.floor(this.d / block);
    if (i === this.index) return;
    this.index = i;
    let sections = [i, i + 1].map(section);
    if (i) sections.unshift(section(i - 1));
    for (let k of ["throws", "pots", "coins", "rugs"])
      this[k] = sections.flatMap((s) => s[k]);
    for (let p of this.picked) if (p < this.d - block) this.picked.delete(p);
  }
  get gap() {
    return 1.65 + 5.25 * (1 - this.pursuit);
  }
  get speed() {
    return (
      (Math.min(11.5, 7.6 + this.d * 0.014) +
        1.2 * clamp((this.d - 300) / 600)) *
      (1 - 0.26 * this.stumble)
    );
  }
  get stumble() {
    return Math.sin(Math.PI * clamp((0.88 - this.inv) / 0.53));
  }
  get caught() {
    return clamp(this.capture / 1.35);
  }
  get score() {
    return (
      Math.floor(this.d * 10) +
      25 * this.count +
      this.dodges * 40 +
      this.near * 15
    );
  }
  get next() {
    return this.throws.find(([d]) => d > this.d);
  }
  get eta() {
    return (this.next[0] - this.d) / this.speed;
  }
  input(key) {
    if (this.phase !== "run") return;
    if (key === "up" && this.jump >= 0.68) this.buffer = 0.13;
    if (key === "up" && !this.jump) {
      this.buffer = this.fall = 0;
      this.slide = 0;
      this.jump = 0.001;
      this.event("jump");
    }
    if (key === "down" && this.slide <= 0.1) {
      this.buffer = 0;
      this.fall = this.y;
      this.slide = 0.78;
      this.event("whoosh");
    }
    if (key === "left" || key === "right") {
      const dest = Math.max(
        -1,
        Math.min(1, this.lane + (key === "left" ? -1 : 1)),
      );
      if (dest !== this.lane) {
        this.from = this.x;
        this.lane = dest;
        this.turn = 0;
      }
    }
  }
  hit() {
    if (this.inv > 0) return;
    this.hp--;
    this.clean = 0;
    this.inv = 0.88;
    this.flash = 0.32;
    this.event("hit");
    if (!this.hp) {
      this.phase = "capture";
      this.buffer = 0;
    }
  }
  advance(dt) {
    while ((this.phase === "run" || this.phase === "capture") && dt > 0) {
      const h = Math.min(dt, 1 / 120);
      dt -= h;
      if (this.phase === "capture") {
        this.capture += h;
        this.time += h;
        this.flash = Math.max(0, this.flash - h);
        this.inv = Math.max(0, this.inv - h);
        this.pursuit = Math.min(1, this.pursuit + h * 2.6);
        this.pace += h * 2 * (1 - this.caught);
        this.y = Math.max(0, this.y - h * 5);
        this.cam += (this.x - this.cam) * h * 8;
        this.camY *= 1 - h * 9;
        if (this.capture >= 1.35) {
          this.phase = "lost";
          this.event("gameover");
        }
        continue;
      }
      const prev = this.d;
      this.d += this.speed * h;
      this.refresh();
      this.time += h;
      this.clean += h;
      // Two seconds close behind, then let the runners fall below the frame.
      const k = clamp((this.clean - 2.25) / 2.55);
      this.pursuit = Math.min(1 - k * k * (3 - 2 * k), this.pursuit + h * 1.7);
      this.pace += h * (1.59 + 0.047 * this.speed);
      this.follow += (this.cam - this.follow) * h * 8;
      this.flash = Math.max(0, this.flash - h);
      this.inv = Math.max(0, this.inv - h);
      this.turn = clamp(
        this.turn +
          h /
            (0.13 +
              0.02 * Math.max(0, Math.abs(this.lane - this.from / width) - 1)),
      );
      this.x =
        this.from +
        (width * this.lane - this.from) * this.turn ** 2 * (3 - 2 * this.turn);
      this.lean +=
        (Math.sign(width * this.lane - this.from) *
          Math.sin(Math.PI * this.turn) -
          this.lean) *
        h *
        18;
      this.cam += (this.x - this.cam) * h * 11;
      this.slide = Math.max(0, this.slide - h);
      this.land = Math.max(0, this.land - h);
      this.buffer -= h;
      if (this.jump) {
        this.jump += h;
        this.y = (6 * this.jump * (0.8 - this.jump)) / 0.64;
        if (this.slide > 0)
          this.y = this.fall * Math.max(0, (this.slide - 0.64) / 0.14);
        if (this.y <= 0) {
          this.y = this.jump = 0;
          this.land = 0.14;
          this.event("land");
          if (this.buffer > 0) this.input("up");
        }
      }
      this.hop += (this.y - this.hop) * h * 6;
      this.duck += ((this.slide > 0.1 ? 1 : 0) - this.duck) * h * 7;
      this.camY += (this.y - this.camY) * h * 9;
      this.stride += h * (1.38 + this.speed * 0.076) * (1 - 0.59 * this.y);
      if (this.eta <= 1.35 && this.warning !== this.next[0]) {
        this.warning = this.next[0];
        this.event("windup");
      }
      for (const [z, lane, height] of this.coins)
        if (
          !this.picked.has(z) &&
          Math.abs(this.d - z) < 0.5 &&
          Math.abs(this.x - lane * width) < 0.59 &&
          Math.abs(this.y - height) < 1.07
        ) {
          this.picked.add(z);
          this.count++;
          this.event("coin");
        }
      for (const [z, lane] of this.pots)
        if (prev < z && this.d >= z) {
          const dx = Math.abs(this.x - lane * width);
          if (dx < 0.45 && this.y < 0.82) this.hit();
          else if (dx < 0.67 && this.y < 1) this.close();
        }
      for (const [z, kind] of this.throws)
        if (prev < z && this.d >= z) {
          const low = kind === "low";
          if (low ? this.y < 0.49 : this.y > 0.38) this.hit();
          else this.clear(low ? this.y < 0.78 : this.y > 0.14);
        }
      for (const z of this.rugs)
        if (prev < z && this.d >= z) {
          if (this.slide < 0.045 || this.y > 0.18) this.hit();
          else this.clear(this.slide < 0.16);
        }
    }
  }
  clear(near) {
    this.dodges++;
    if (near) this.close();
    else this.event("whoosh");
  }
  close() {
    this.near++;
    this.lastClose = this.time;
    this.event("nearmiss");
  }
}
