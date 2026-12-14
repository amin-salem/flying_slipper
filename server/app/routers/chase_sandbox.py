"""Offline developer checkout rehearsal. Never mounted for a real provider."""
import json

from fastapi import APIRouter, Depends, HTTPException
from pydantic import Field
from sqlalchemy import select, update
from sqlalchemy.exc import IntegrityError

from .. import game_rules
from ..config import get_settings
from ..models import ChaseProfile, Purchase
from ..schemas import VerifyIn
from ..services.bazaar import BazaarClient, get_bazaar
from .chase import DB, User

router = APIRouter(prefix="/v1/chase/sandbox")


class Receipt(VerifyIn):
    revision: int = Field(ge=1)


@router.post("/verify")
async def verify(body: Receipt, db: DB, user: User, provider: BazaarClient = Depends(get_bazaar)):
    settings = get_settings()
    if not (settings.env == "dev" and settings.chase_store_sandbox
            and settings.bazaar_mode == provider.s.bazaar_mode == "fake"):
        raise HTTPException(404)
    sku, token = body.product_id, body.purchase_token
    ad = sku == "rewarded"
    if ad:
        # Stand-in for a signed server callback, intentionally restricted to fixtures.
        if not token.startswith("test-ad-completed-"):
            raise HTTPException(422, "incomplete_ad")
        grants = [{"type": "coins", "amount": 5}]
    else:
        if sku not in {"coins_small", "coins_medium", "coins_large"} or token.startswith("test-ad-"):
            raise HTTPException(422, "unknown_product")
        check = await provider.check_inapp(sku, token)
        if not check.valid or check.refunded or check.consumed:
            raise HTTPException(422, "invalid_order")
        grants = game_rules.grants_for_product(sku, None, None)

    row = await db.scalar(select(ChaseProfile).where(
        ChaseProfile.player_id == user.id).with_for_update())
    if not row:
        raise HTTPException(409, "save_first")
    previous = await db.scalar(select(Purchase).where(Purchase.purchase_token == token))
    if previous:
        if (previous.player_id != user.id or previous.product_id != sku
                or previous.status != "granted" or previous.raw != {"chase_fixture": True}):
            raise HTTPException(409, "receipt_conflict")
        return {"status": "already_granted", "consume": not ad, "revision": row.revision}
    try:
        save = json.loads(row.snapshot["save"])
        balance = save["balance"]
        amount = game_rules.coins_in(grants)
        if type(balance) is not int or not 0 <= balance <= 2147483647 - amount:
            raise ValueError()
        save["balance"] += amount
        encoded = json.dumps(save, ensure_ascii=False, allow_nan=False, separators=(",", ":"))
        if len(encoded) > 16000:
            raise ValueError()
    except (ValueError, KeyError, TypeError, RecursionError):
        raise HTTPException(409, "valid_save_required")
    result = await db.execute(update(ChaseProfile).where(
        ChaseProfile.player_id == user.id, ChaseProfile.revision == body.revision
    ).values(snapshot={"save": encoded}, revision=body.revision + 1))
    if result.rowcount != 1:
        raise HTTPException(409, "refresh_before_checkout")
    db.add(Purchase(player_id=user.id, purchase_token=token, product_id=sku,
                    status="granted", grants=grants, coins=amount, raw={"chase_fixture": True}))
    try:
        await db.commit()
    except IntegrityError:
        await db.rollback()
        raise HTTPException(409, "retry_receipt")
    return {"status": "granted", "consume": not ad, "revision": body.revision + 1}
