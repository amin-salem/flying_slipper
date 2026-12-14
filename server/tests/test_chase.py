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
