from datetime import datetime
from .conftest import new_player
from app.routers.chase import week

ROOT = "/v1/chase/"


def test_tehran_saturday():
    assert week(datetime(2026,12,11,20,29)) + 1 == week(datetime(2026,12,11,20,30))


async def test_chase(client):
    a,b = [(await new_player(client, d))["headers"] for d in ("ali-test","arash-test")]
    async def hub(h):
        return (await client.get(ROOT+"hub",headers=h)).json()
    async def post(path,h,**body):
        return await client.post(ROOT+path,headers=h,json=body)
    assert (await client.get(ROOT+"hub")).status_code == 401
    first = await hub(a)
    assert (await post("save",a,revision=0,save='{"xp":5}')).status_code==200
    assert (await post("save",a,revision=0,save='{"xp":7}')).status_code==409
    assert (await hub(a))["save"]=='{"xp":5}'
    assert (await hub(b))["save"]==''
    assert (await post("friend",b,code=first["code"])).status_code==200
    start=(await post("start",a)).json()
    trace=[15130,30130,45130,60130,76130]
    async def submit(h,t):
        return (await post("finish",h,ticket=start["ticket"],trace=t)).status_code
    assert await submit(b,trace)==409
    assert await submit(a,[999999]*5)==422
    assert await submit(a,trace*5)==422
    assert await submit(a,trace)==200
    assert await submit(a,trace)==409
    other=await hub(b)
    for group in ("weekly","overall","friends"):
        assert {"code":first["code"],"meters":7} in other[group]
    ghost=(await post("start",b,code=first["code"])).json()
    assert ghost["seed"]==start["seed"] and ghost["trace"]==trace


async def test_session(client):
    payload=dict(username="unity_player",password="test-only-secret")
    assert (await client.post(ROOT+"session",json=payload)).status_code==401
    assert (await client.post(ROOT+"session",json=dict(payload,create=True))).status_code==200
    assert (await client.post(ROOT+"session",json=dict(payload,create=True))).status_code==409
    token=(await client.post(ROOT+"session",json=payload)).json()["token"]
    assert (await client.get(ROOT+"hub",headers={"Authorization":"Bearer "+token})).status_code==200


def test_impossible_run():
    import pytest
    from fastapi import HTTPException
    from app.routers.chase import distance
    with pytest.raises(HTTPException, match="missed_gates"):
        distance([dm*1000+130 for dm in range(15,1000,15)],15)


async def test_social_ranks(client):
    a, b = [(await new_player(client, d))["headers"] for d in ("friend-38a", "friend-38b")]
    async def get(h):
        return (await client.get(ROOT+"hub", headers=h)).json()
    ca, cb = (await get(a))["code"], (await get(b))["code"]
    assert (await get(a))["weeklyRank"] == 0
    for h, code in ((a, cb), (b, ca)):
        assert (await client.post(ROOT+"friend", headers=h, json={"code":code})).status_code == 200
        ticket = (await client.post(ROOT+"start", headers=h, json={})).json()["ticket"]
        payload = {"ticket":ticket, "trace":[16000*i+130 for i in range(1,6)]}
        assert (await client.post(ROOT+"finish", headers=h, json=payload)).status_code == 200
    assert (await get(a))["mutual"] == [cb]
    for h, code in ((a, ca), (b, cb)):
        result = await get(h)
        for key in ("weekly", "overall"):
            assert result[key][result[key+"Rank"]-1]["code"] == code
    assert (await client.post(ROOT+"unfollow", headers=a, json={"code":cb})).status_code == 200
    assert (await get(a))["following"] == [] and (await get(b))["mutual"] == []


def test_truck_bypass():
    from app.routers.chase import distance
    def pose(dm):
        if abs(dm%640-210)<20:
            return 135
        if abs(dm%640-620)<20:
            return 260 if abs(dm%1920-1260)<20 else 139
        return 130
    assert distance([dm*1000+pose(dm) for dm in range(15,6001,15)],81)==600


async def test_neighborhood_cup(client):
    from app.models import Player, ChaseBest
    from app.db import engine
    from app.routers.chase import neighborhood, cup
    from sqlalchemy.ext.asyncio import AsyncSession
    assert [neighborhood(code) for code in ("B99999","C22222","N99999","P22222")]==[0,1,1,2]
    h = (await new_player(client,"cup-test-user"))["headers"]
    view = (await client.get(ROOT+"hub",headers=h)).json()
    assert len(view["neighborhoods"])==3 and view["team"]==neighborhood(view["code"])
    async with AsyncSession(engine) as db:
        for i in range(8):
            p = Player(device_id=f"cup-{i}", nickname="test", secret_hash="test",
                       invite_code=f"2cup{i}", banned=i==7)
            db.add(p)
            await db.flush()
            db.add(ChaseBest(player_id=p.id,period=101,meters=10+i,trace=[]))
        await db.flush()
        assert await cup(db,101)==[70,0,0]
        assert await cup(db,102)==[0,0,0]
        await db.rollback()
