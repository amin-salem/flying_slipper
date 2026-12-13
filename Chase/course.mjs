export const finishLine = 60;
export const width = 1.18;
export const pots = [
  [7, 0],
  [18, 1],
  [18, 0],
  [31, -1],
  [37, 0],
  [37, -1],
  [47, 1],
  [47, -1],
  [57, 0],
];
export const throws = [
  [12, "low"],
  [24, "high"],
  [34, "low"],
  [42, "high"],
  [52, "low"],
];
export const coins = [
  [1, 1],
  [8, 1],
  [14, -1],
  [20, -1],
  [25, 0],
  [32, 1],
  [39, 1],
  [44, 0],
  [49, 0],
  [54, -1],
].flatMap(([start, lane]) =>
  Array.from({ length: 4 }, (_, i) => [start + i * 0.87, lane]),
);
export function lift(z) {
  return Math.max(
    0,
    ...throws
      .filter((t) => t[1] === "low")
      .map(([d]) => 1.15 * (1 - ((z - d) / 1.45) ** 2)),
  );
}
const clamp = (x) => Math.max(0, Math.min(1, x));
export class Run {
  constructor(event = () => {}) {
    Object.assign(this, {
      event,
      d: 0,
      time: 0,
      x: 0,
      from: 0,
      lane: 0,
      turn: 1,
      jump: 0,
      y: 0,
      hp: 3,
      count: 0,
      flash: 0,
      inv: 0,
      phase: "ready",
      picked: new Set(),
      resolved: new Set(),
      warned: new Set(),
    });
  }
  get speed() {
    return 2.45 + 0.01 * this.d;
  }
  get score() {
    return Math.floor(this.d * 10) + 25 * this.count + this.resolved.size * 40;
  }
  get next() {
    return throws.find(([d]) => d > this.d);
  }
  get eta() {
    return this.next
      ? 100 * Math.log((245 + this.next[0]) / (245 + this.d))
      : Infinity;
  }
  input(key) {
    if (this.phase !== "run") return;
    if (key === "up" && !this.jump) {
      this.jump = 0.001;
      this.event("jump");
    }
    if (key === "down" && this.jump) this.jump = Math.max(0.56, this.jump);
    if (key === "left" || key === "right") {
      let dest = Math.max(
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
      this.d = Math.min(finishLine, (245 + prev) * Math.exp(0.01 * h) - 245);
      this.time += h;
      this.flash = Math.max(0, this.flash - h);
      this.inv = Math.max(0, this.inv - h);
      this.turn = clamp(this.turn + h / 0.21);
      this.x =
        this.from +
        (width * this.lane - this.from) * this.turn ** 2 * (3 - 2 * this.turn);
      if (this.jump) {
        this.jump += h;
        if (this.jump >= 0.92) {
          this.jump = 0;
          this.event("land");
        }
      }
      this.y = (1.38 * 4 * this.jump * (0.92 - this.jump)) / (0.92 * 0.92);
      if (this.eta <= 1.55 && !this.warned.has(this.next[0])) {
        this.warned.add(this.next[0]);
        this.event("windup");
      }
      for (const [z, lane] of coins)
        if (
          !this.picked.has(z) &&
          Math.abs(this.d - z) < 0.31 &&
          Math.abs(this.x - lane * width) < 0.48 &&
          Math.abs(this.y - lift(z)) < 0.94
        ) {
          this.picked.add(z);
          this.count++;
          this.event("coin");
        }
      for (const [z, lane] of pots)
        if (
          Math.abs(z - this.d) < 0.3 &&
          Math.abs(this.x - lane * width) < 0.46 &&
          this.y < 0.87
        )
          this.hit();
      for (const [z, kind] of throws)
        if (prev < z && this.d >= z) {
          if (kind === "low" ? this.y < 0.58 : this.y > 0.28) this.hit();
          else {
            this.resolved.add(z);
            this.event("whoosh");
          }
        }
      if (this.d === finishLine && this.hp) {
        this.phase = "won";
        this.event("reward");
      }
    }
  }
}
