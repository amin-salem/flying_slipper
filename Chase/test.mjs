import assert from "node:assert/strict";
import { Run, throws, pots, coins } from "./course.mjs";
function play(fps, steps) {
  const r = new Run();
  r.phase = "run";
  while (r.phase === "run") {
    while (steps.length && r.d >= steps[0][0]) r.input(steps.shift()[1]);
    r.advance(1 / fps);
  }
  return r;
}
for (const fps of [12, 30, 60, 120]) {
  const r = play(fps, [
    [0, "right"],
    [10.8, "up"],
    [13, "left"],
    [13.8, "left"],
    [23, "right"],
    [30, "right"],
    [32.7, "up"],
    [43, "left"],
    [50.6, "up"],
    [53, "left"],
  ]);
  assert.equal(r.phase, "won");
  assert.equal(r.hp, 3);
  assert.equal(r.resolved.size, throws.length);
  assert.equal(r.count, coins.length);
  assert.equal(play(fps, []).phase, "lost");
}
const r = new Run();
r.phase = "run";
r.advance(1);
r.phase = "pause";
let d = r.d;
r.advance(3);
assert.equal(r.d, d);
r.phase = "run";
r.d = 23;
r.input("up");
r.advance(0.45);
assert.equal(r.hp, 2);
console.log(
  "Clean runs, collisions, high throw, coin routes and pause verified",
);
