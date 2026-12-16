"""Ranked course v1. The server derives distance, collisions and ghost from inputs."""
from datetime import timedelta

LIMIT = 60 * 64 * 6
GATES = (11, 21, 32, 43, 56, 62)


def day_id(now):
    return (now + timedelta(minutes=210)).date().toordinal() - 1


def daily_seed(day):
    return (day * 7919 + 149) & 0x7fffffff


def layout(seed, section):
    # Same uint32 hash as Unity Course. Only lane and height rules apply in this mode.
    mask = 0xffffffff
    x = (seed + 0x9e3779b9 * (section+1)) & mask
    x = ((x ^ (x >> 16)) * 0x7feb352d) & mask
    x = ((x ^ (x >> 15)) * 0x846ca68b) & mask
    x ^= x >> 16
    entry = -1 if section and x & 1 else 1
    middle = -1 if not section else (0 if section < 4 or x & 2 else -entry)
    leap = bool(section and (x & 16 or (section >= 9 and x & 128)))
    return entry, middle, leap


def replay(seed, inputs, ticks):
    if not 1 <= ticks <= LIMIT:
        raise ValueError("duration")
    lane = old = cursor = misses = 0
    turn = jump = slide = -100
    trace = []
    last = -3
    for tick in range(ticks):
        if cursor < len(inputs):
            start, cmd = divmod(inputs[cursor], 4)
            if start == tick:
                if tick - last < 3:
                    raise ValueError("cadence")
                last = tick
                cursor += 1
                if cmd < 2:
                    dest = lane + (1 if cmd else -1)
                    if abs(dest) > 1 or tick-turn < 6:
                        raise ValueError("turn")
                    old, lane, turn = lane, dest, tick
                elif cmd == 2:
                    if tick-jump < 48:
                        raise ValueError("jump")
                    jump, slide = tick, -100
                else:
                    if tick-slide < 46:
                        raise ValueError("slide")
                    slide, jump = tick, -100
        frame = tick+1
        airborne = 4 <= frame-jump <= 44
        duck = 1 <= frame-slide <= 46
        if frame % 6 == 0:
            section, z = divmod(frame//6, 64)
            if z in GATES:
                entry, middle, leap = layout(seed, section)
                if z in (11,32,56):
                    goal = {11:entry,32:middle,56:0}[z]
                    safe = lane == goal and frame-turn >= 3
                elif z == 62:
                    safe = duck
                elif z == 43 and not leap:
                    safe = not airborne
                else:
                    safe = airborne
                misses += int(not safe)
        if frame % 12 == 0 or frame == ticks:
            u = min(1, (frame-turn)/6)
            x = old+(lane-old)*u*u*(3-2*u)
            height = min(1, (frame-jump)/48)
            pose = 9 if duck else round(32*height*(1-height))
            trace.append(frame*10//6*1000 + round(13+13*x)*10 + pose)
        if misses == 3:
            if frame != ticks:
                raise ValueError("after loss")
            break
    if cursor != len(inputs) or (misses != 3 and ticks != LIMIT):
        raise ValueError("incomplete")
    return ticks//6, trace
