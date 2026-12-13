import { Run, block, section } from "./course.mjs";
import assert from "node:assert/strict";
for (const fps of [12, 30, 60, 120]) {
  const r = new Run();
  r.phase = "run";
  for (let i = 0; i < 30; i++) {
    const c = section(i),
      s = c.coins[0][1];
    function to(z) {
      while (r.d < z) {
        assert.equal(r.phase, "run");
        r.advance(1 / fps);
      }
    }
    function lane(l) {
      while (r.lane !== l) r.input(r.lane < l ? "right" : "left");
    }
    const d = i * block;
    lane(s);
    to(d + 21 - 0.4 * r.speed);
    r.input("up");
    to(d + 24.5);
    lane(-s);
    to(d + 36);
    lane(c.coins[18][1]);
    if (c.throws[1][1] === "low") {
      to(d + 43 - 0.4 * r.speed);
      r.input("up");
    }
    to(d + 47);
    lane(0);
    to(d + 59);
    r.input("down");
    to(d + 64);
    assert.equal(r.hp, 3);
    assert.equal(r.dodges, (i + 1) * 3);
    assert(r.picked.size <= 90);
    assert.equal(r.count, (i + 1) * 30);
  }
  console.log(fps, r.count, r.d);
}
let r = new Run();
r.phase = "run";
r.advance(100);
assert.equal(r.phase, "lost");
const practice = () => {
  const r = new Run();
  r.phase = "run";
  return r;
};
r = practice();
r.input("up");
r.advance(0.74);
r.input("up");
r.advance(0.1);
assert(r.jump > 0 && r.jump < 0.1);
r.input("down");
r.advance(0.18);
assert(r.slide > 0 && r.y === 0);
r = practice();
r.input("right");
while ((21 - r.d) / r.speed > 0.095) r.advance(1 / 240);
r.input("up");
r.advance(0.24);
assert.equal(r.near, 1);
assert.equal(r.hp, 3);
assert.equal(r.clean > 2.25, true);
r = practice();
r.input("right");
r.advance(2.25);
assert.equal(r.pursuit, 1);
r.input("up");
r.advance(1);
assert(r.pursuit > 0 && r.pursuit < 1);
r.input("left");
r.input("left");
r.advance(1.7);
assert.equal(r.hp, 3);
assert.equal(r.pursuit, 0);
r.input("up");
r.advance(1.2);
assert.equal(r.hp, 2);
assert.equal(r.pursuit, 1);
const events = [];
r = new Run((name) => events.push(name));
r.phase = "run";
r.input("right");
r.advance(0.132);
assert.equal(r.x, 1.28);
r.input("left");
r.advance(1.55);
assert(r.stumble > 0.8 && r.speed < 6.2);
r.advance(0.5);
assert(r.speed > 7.6);
while (r.hp) r.advance(0.01);
const stop = r.d;
r.advance(0.65);
assert.equal(r.phase, "capture");
assert.equal(r.d, stop);
r.advance(4);
assert.equal(r.phase, "lost");
assert.equal(r.d, stop);
assert.equal(events.filter((x) => x === "gameover").length, 1);
