from datetime import datetime, timedelta

import pytest

from app.routers import chase
from app.services.daily_replay import LIMIT, layout, replay
from .conftest import new_player


def test_replay():
    assert replay(42, [], 192)[0] == 32
    assert replay(42, [121], 336)[0] == 56
    assert replay(42, [121, 410, 1419], 510)[1][-1] // 10000 == 85
    for moves, ticks in [([], 191), ([], 193), ([0, 1], 192), ([1, 17], 192),
                         ([1, 25], 192), ([2, 14], 192), ([3, 15], 192), ([800], 192)]:
        with pytest.raises(ValueError):
            replay(42, moves, ticks)
    moves = []
    for section in range(60):
        start = section * 384
        entry, middle, leap = layout(42, section)
        moves.extend([(start+30)*4+int(entry > 0), (start+102)*4+2])
        for step in range(abs(middle-entry)):
            moves.append((start+144+12*step)*4+int(middle > entry))
        if leap:
            moves.append((start+234)*4+2)
        if middle:
            moves.append((start+306)*4+int(middle < 0))
        moves.append((start+354)*4+3)
    assert replay(42, moves, LIMIT)[0] == 3840


async def test_daily(client, monkeypatch):
    now = datetime(2026, 12, 16, 20, 29)
    monkeypatch.setattr(chase, "utcnow", lambda: now)
    a, b = [(await new_player(client, d))["headers"] for d in ("daily-user-a", "daily-user-b")]
    root = "/v1/chase/"

    async def get(headers):
        return (await client.get(root+"daily", headers=headers)).json()

    async def post(headers, path, **body):
        return await client.post(root+"daily/"+path, headers=headers, json=body)

    assert (await client.get(root+"daily")).status_code == 401
    await client.get(root+"hub", headers=a)
    first = await get(a)
    day = first["day"]
    assert (await post(a, "start", day=day-1)).status_code == 409
    assert (await post(b, "start", day=day, code=first["code"])).status_code == 404
    ticket = (await post(a, "start", day=day)).json()["ticket"]
    body = dict(ticket=ticket, moves=[121], ticks=336)
    assert (await post(a, "finish", **body)).status_code == 422
    now += timedelta(seconds=7)
    assert (await post(b, "finish", **body)).status_code == 409
    assert (await post(a, "finish", ticket=ticket, moves=[], ticks=336)).status_code == 422
    assert (await post(a, "finish", **body)).json()["meters"] == 56
    assert (await post(a, "finish", **body)).status_code == 409
    ghost = (await post(b, "start", day=day, practice=True, code=first["code"])).json()
    assert ghost["trace"][-1]//10000 == 56 and ghost["ticket"] == ""
    assert (await get(b))["attempts"] == 0
    await client.get(root+"hub", headers=b)
    await client.post(root+"friend", headers=b, json={"code": first["code"]})
    assert (await get(b))["friends"] == [{"code": first["code"], "meters": 56}]
    old = (await post(a, "start", day=day)).json()["ticket"]
    last = (await post(a, "start", day=day)).json()["ticket"]
    other = (await post(b, "start", day=day)).json()["ticket"]
    now += timedelta(seconds=7)
    assert (await post(a, "finish", ticket=old, moves=[], ticks=192)).status_code == 409
    assert (await post(a, "finish", ticket=last, moves=[], ticks=192)).status_code == 200
    assert (await post(b, "finish", ticket=other, moves=[121], ticks=336)).status_code == 200
    assert (await post(a, "start", day=day)).status_code == 409
    assert (await post(a, "start", day=day, practice=True)).status_code == 200
    board = await get(a)
    assert board["meters"] == 56 and board["attempts"] == 3
    assert board["daily"] == sorted(board["daily"], key=lambda row: row["code"])
    assert board["daily"][board["dailyRank"]-1]["code"] == first["code"]
    now += timedelta(minutes=1)
    assert (await get(a))["daily"] == [] and (await get(a))["attempts"] == 0
