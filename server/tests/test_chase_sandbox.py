import json
from app.config import get_settings
from .conftest import new_player


async def test_sandbox(client, monkeypatch):
    url = "/v1/chase/"
    a, b = [(await new_player(client, d))["headers"] for d in ("sandbox-a", "sandbox-b")]
    for h in (a, b):
        await client.get(url+"hub", headers=h)
        response = await client.post(url+"save", headers=h, json={
            "revision": 0, "save": '{"balance":17,"season":{"xp":3}}'})
        assert response.status_code == 200

    async def verify(token="test-order-1", sku="coins_small", revision=1, headers=a):
        return await client.post(url+"sandbox/verify", headers=headers, json={
            "purchase_token": token, "product_id": sku, "revision": revision})

    assert (await verify("invalid")).status_code == 422
    assert (await verify()).json() == dict(status="granted", consume=True, revision=2)
    assert (await verify()).json()["status"] == "already_granted"
    assert (await verify(headers=b)).status_code == 409
    assert (await verify(sku="coins_large")).status_code == 409
    assert (await verify("test-order-2")).status_code == 409
    assert (await verify("test-ad-skipped-3", "rewarded", 2)).status_code == 422
    assert (await verify("test-ad-completed-3", "rewarded", 2)).json()["consume"] is False
    assert (await verify("test-ad-completed-3", "rewarded", 2)).json()["status"] == "already_granted"
    hub = (await client.get(url+"hub", headers=a)).json()
    assert json.loads(hub["save"]) == {"balance": 1022, "season": {"xp": 3}}
    assert hub["revision"] == 3
    monkeypatch.setattr(get_settings(), "chase_store_sandbox", False)
    assert (await verify()).status_code == 404
