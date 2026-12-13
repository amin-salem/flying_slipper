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
      x: 0,
      cam: 0,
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
  get speed() {
    return Math.min(11.5, 7.6 + this.d * 0.014);
  }
  get score() {
    return Math.floor(this.d * 10) + 25 * this.count + this.dodges * 40;
  }
  get next() {
    return this.throws.find(([d]) => d > this.d);
  }
  get eta() {
    return (this.next[0] - this.d) / this.speed;
  }
  input(key) {
    if (this.phase !== "run") return;
    if (key === "up" && !this.jump) {
      this.slide = 0;
      this.jump = 0.001;
      this.event("jump");
    }
    if (key === "down") {
      if (this.jump) this.jump = Math.max(0.65, this.jump);
      this.slide = 0.76;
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
    this.inv = 0.86;
    this.flash = 0.38;
    this.event("hit");
    if (!this.hp) {
      this.phase = "lost";
      this.event("gameover");
    }
  }
  advance(dt) {
    while (this.phase === "run" && dt > 0) {
      const h = Math.min(dt, 1 / 120);
      dt -= h;
      const prev = this.d;
      this.d += this.speed * h;
      this.refresh();
      this.time += h;
      this.flash = Math.max(0, this.flash - h);
      this.inv = Math.max(0, this.inv - h);
      this.turn = clamp(this.turn + h / 0.16);
      this.x =
        this.from +
        (width * this.lane - this.from) * this.turn ** 2 * (3 - 2 * this.turn);
      this.cam += (this.x - this.cam) * (1 - Math.exp(-h * 12));
      this.slide = Math.max(0, this.slide - h);
      this.land = Math.max(0, this.land - h);
      if (this.jump) {
        this.jump += h;
        if (this.jump >= 0.8) {
          this.jump = 0;
          this.land = 0.13;
          this.event("land");
        }
      }
      this.y = (1.5 * 4 * this.jump * (0.8 - this.jump)) / 0.64;
      this.stride +=
        h * (1.38 + this.speed * 0.076) * (1 - (0.9 * this.y) / 1.5);
      if (this.eta <= 1.38 && this.warning !== this.next[0]) {
        this.warning = this.next[0];
        this.event("windup");
      }
      for (const [z, lane, height] of this.coins)
        if (
          !this.picked.has(z) &&
          Math.abs(this.d - z) < 0.44 &&
          Math.abs(this.x - lane * width) < 0.56 &&
          Math.abs(this.y - height) < 1.02
        ) {
          this.picked.add(z);
          this.count++;
          this.event("coin");
        }
      for (const [z, lane] of this.pots)
        if (
          Math.abs(z - this.d) < 0.36 &&
          Math.abs(this.x - lane * width) < 0.5 &&
          this.y < 0.92
        )
          this.hit();
      for (const [z, kind] of this.throws)
        if (prev < z && this.d >= z) {
          if (kind === "low" ? this.y < 0.58 : this.y > 0.28) this.hit();
          else {
            this.dodges++;
            this.event("whoosh");
          }
        }
      for (const z of this.rugs)
        if (prev < z && this.d >= z) {
          if (this.slide < 0.08 || this.slide > 0.71 || this.y > 0.14)
            this.hit();
          else {
            this.dodges++;
            this.event("nearmiss");
          }
        }
    }
  }
}
