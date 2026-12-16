"""Opt-in Unity competition. Only timed runs feed the boards, never cloud snapshots."""
from datetime import timedelta
from typing import Annotated
from fastapi import APIRouter, Depends, HTTPException
from pydantic import BaseModel, Field
from sqlalchemy import select, update, func, or_, and_
from sqlalchemy.ext.asyncio import AsyncSession

from ..config import get_settings
from ..db import get_session
from sqlalchemy.exc import IntegrityError
from ..services.daily_replay import LIMIT, daily_seed, day_id, replay
from ..models import ChaseDaily, ChaseBest, ChaseProfile, Player, new_id, utcnow
from ..security import current_player

router = APIRouter(prefix="/v1/chase")
DB = Annotated[AsyncSession, Depends(get_session)]
User = Annotated[Player, Depends(current_player)]


def week(now):
    # Saturday in Tehran starts a fresh course.
    return ((now + timedelta(hours=3, minutes=30)).date().toordinal() + 1) // 7


async def profile(db, user):
    row = await db.scalar(select(ChaseProfile).where(ChaseProfile.player_id == user.id).with_for_update())
    if not row:
        row = ChaseProfile(player_id=user.id)
        db.add(row)
        await db.flush()
    return row


class Change(BaseModel):
    revision: int = Field(ge=0)
    save: str = Field(min_length=2, max_length=16000)


@router.post("/save")
async def save(body: Change, db: DB, user: User):
    result = await db.execute(update(ChaseProfile).where(
        ChaseProfile.player_id == user.id, ChaseProfile.revision == body.revision
    ).values(snapshot={"save": body.save}, revision=body.revision+1))
    if result.rowcount != 1:
        raise HTTPException(409, "refresh_before_save")
    await db.commit()
    return {"revision": body.revision+1}


class Friend(BaseModel):
    code: str = Field(min_length=4, max_length=12)


@router.post("/friend")
async def friend(body: Friend, db: DB, user: User):
    code = body.code.strip().upper()
    other = await db.scalar(select(Player).join(ChaseProfile).where(
        Player.invite_code == code, Player.banned.is_(False)))
    if not other or other.id == user.id:
        raise HTTPException(404, "no_rival")
    row = await profile(db, user)
    if code not in row.follows:
        if len(row.follows) >= 50:
            raise HTTPException(409, "full")
        row.follows = row.follows + [code]
    await db.commit()
    return {"code": code}


@router.post("/unfollow")
async def unfollow(body: Friend, db: DB, user: User):
    row = await profile(db, user)
    code = body.code.strip().upper()
    row.follows = [c for c in row.follows if c != code]
    await db.commit()
    return {"code": code}


def visible():
    return (Player.banned.is_(False), Player.suspicious < get_settings().suspicious_threshold)


# Split the random public code alphabet into three groups. No location data.
def neighborhood(code):
    return 0 if code < "C" else 1 if code < "P" else 2


async def cup(db, period):
    totals = []
    code = Player.invite_code
    for group in (code < "C", and_(code >= "C", code < "P"), code >= "P"):
        scores = await db.scalars(select(ChaseBest.meters).join(Player).where(
            ChaseBest.period == period, group, *visible()
        ).order_by(ChaseBest.meters.desc()).limit(5))
        totals.append(sum(scores))
    return totals


@router.get("/hub")
async def hub(db: DB, user: User):
    row = await profile(db, user)
    period = week(utcnow())

    async def board(key, friends=False):
        q = select(Player.invite_code, ChaseBest.meters).join(
            ChaseBest, Player.id == ChaseBest.player_id).where(ChaseBest.period == key, *visible())
        if friends:
            q = q.where(Player.invite_code.in_([user.invite_code] + row.follows))
        rows = await db.execute(q.order_by(ChaseBest.meters.desc(), Player.invite_code).limit(51 if friends else 10))
        return [{"code": c, "meters": m} for c, m in rows]

    async def rank(key):
        best = await db.get(ChaseBest, (user.id, key))
        if not best or user.suspicious >= get_settings().suspicious_threshold:
            return 0
        ahead = or_(ChaseBest.meters > best.meters,
                    and_(ChaseBest.meters == best.meters, Player.invite_code < user.invite_code))
        return 1 + await db.scalar(select(func.count()).select_from(ChaseBest).join(Player).where(
            ChaseBest.period == key, ahead, *visible()))

    contacts = await db.execute(select(Player.invite_code, ChaseProfile.follows).join(ChaseProfile)
                                .where(Player.invite_code.in_(row.follows), *visible()))
    mutual = [code for code, follows in contacts if user.invite_code in follows]
    data = dict(team=neighborhood(user.invite_code), neighborhoods=await cup(db, period),
                weeklyRank=await rank(period), overallRank=await rank(0), mutual=mutual,
                code=user.invite_code, revision=row.revision, save=row.snapshot.get("save", ""),
                weekly=await board(period), overall=await board(0), friends=await board(period, True),
                following=row.follows)
    await db.commit()
    return data


class Race(BaseModel):
    code: str = Field(default="", max_length=12)


@router.post("/start")
async def start(body: Race, db: DB, user: User):
    row = await profile(db, user)
    row.opened, row.ticket = utcnow(), new_id()
    period = week(row.opened)
    ghost = []
    if body.code:
        ghost = await db.scalar(select(ChaseBest.trace).join(Player).where(
            Player.invite_code == body.code, ChaseBest.period == period, *visible()))
        if not ghost:
            raise HTTPException(404, "no_weekly_ghost")
    await db.commit()
    return {"seed": period, "ticket": row.ticket, "trace": ghost}


class Finish(BaseModel):
    ticket: str = Field(min_length=32, max_length=32)
    trace: list[Annotated[int, Field(strict=True, ge=0, le=500000000)]] = Field(min_length=5, max_length=12000)


def distance(trace, seconds):
    if len(trace) > (seconds+1)*5 or seconds > 3600:
        raise HTTPException(422, "clock")
    prev = misses = 0
    gate = 210
    cleared = False
    truck_side = 0
    for sample in trace:
        dm, pose = divmod(sample, 1000)
        # 200 ms steps, normal pace <=14.2 m/s, no boosts in ranked mode.
        if not 1 <= dm-prev <= 29 or pose > 269 or dm-prev > 16+dm*.003:
            raise HTTPException(422, "invalid_path")
        # A player with three hearts cannot ignore three full-width gates.
        # Use a wide sampling window to allow short slides and interpolated frames.
        if abs(dm-gate) <= 42:
            # A raised truck replaces the carpet every third section.
            # Require a consistent outside lane across its wheel tracks.
            if gate % 1920 == 1260 and abs(dm-gate) <= 16:
                lane = -1 if pose//10 <= 3 else 1 if pose//10 >= 23 else 0
                truck_side = lane if lane and truck_side in (0, lane) else 2
            action = pose % 10
            if (gate % 640 == 210 and 0 < action < 9) or (gate % 640 == 620 and action == 9):
                cleared = True
        if dm > gate + 42:
            misses += int(not cleared and abs(truck_side) != 1)
            truck_side = 0
            if misses >= 3:
                raise HTTPException(422, "missed_gates")
            gate += 410 if gate % 640 == 210 else 230
            cleared = False
        prev = dm
    return prev//10


@router.post("/finish")
async def finish(body: Finish, db: DB, user: User):
    row = await profile(db, user)
    now = utcnow()
    period = week(now)
    if row.ticket != body.ticket or week(row.opened) != period:
        raise HTTPException(409, "stale_ticket")
    meters = distance(body.trace, (now-row.opened).total_seconds())
    result = await db.execute(update(ChaseProfile).where(
        ChaseProfile.player_id == user.id, ChaseProfile.ticket == body.ticket).values(ticket=""))
    if result.rowcount != 1:
        raise HTTPException(409, "already_finished")
    for key in (0, period):
        best = await db.get(ChaseBest, (user.id, key))
        if best is None:
            best = ChaseBest(player_id=user.id, period=key)
            db.add(best)
        elif best.meters >= meters:
            continue
        best.meters, best.trace = meters, body.trace if key else []
    await db.commit()
    return {"meters": meters}


class Credentials(BaseModel):
    username: str = Field(min_length=3, max_length=16)
    password: str = Field(min_length=6, max_length=64)
    create: bool = False


@router.post("/session")
async def session(body: Credentials, db: DB):
    """Issue a memory-only session without rotating another installation's device key."""
    from sqlalchemy.exc import IntegrityError
    from .. import accounts
    from ..models import SaveSlot
    from ..security import hash_secret, make_token, new_secret
    from ..util import default_nickname, unique_invite_code
    name = accounts.normalize_username(body.username)
    if not name:
        raise HTTPException(422, "invalid_name")
    player = await db.scalar(select(Player).where(Player.username == name))
    if body.create:
        if player:
            raise HTTPException(409, "taken")
        player = Player(username=name, password_hash=accounts.hash_password(body.password),
                        device_id=new_id(), secret_hash=hash_secret(new_secret()),
                        nickname=default_nickname(), invite_code=await unique_invite_code(db))
        db.add(player)
        try:
            await db.flush()
            db.add(SaveSlot(player_id=player.id, data={}))
            db.add(ChaseProfile(player_id=player.id))
            await db.commit()
        except IntegrityError:
            raise HTTPException(409, "taken")
    elif not player or not accounts.check_password(body.password, player.password_hash):
        raise HTTPException(401, "invalid_login")
    if player.banned:
        raise HTTPException(403, "banned")
    return {"token": make_token(player.id, player.token_gen)[0]}


# Daily events use a separate ledger. Never accept local bests or weekly ghost data.
@router.get("/daily")
async def daily_board(db: DB, user: User):
    day = day_id(utcnow())
    row = await db.get(ChaseDaily, (user.id, day))
    base = select(Player.invite_code, ChaseDaily.meters).join(ChaseDaily).where(
        ChaseDaily.day == day, ChaseDaily.meters > 0, *visible())
    ordered = base.order_by(ChaseDaily.meters.desc(), Player.invite_code)
    profile_row = await db.get(ChaseProfile, user.id)
    following = profile_row.follows if profile_row else []
    rank = 0
    if row and row.meters and not user.banned and user.suspicious < get_settings().suspicious_threshold:
        ahead = or_(ChaseDaily.meters > row.meters,
                    and_(ChaseDaily.meters == row.meters, Player.invite_code < user.invite_code))
        rank = 1 + await db.scalar(select(func.count()).select_from(base.where(ahead).subquery()))

    async def scores(query):
        return [dict(code=c, meters=m) for c, m in await db.execute(query)]

    return dict(day=day, code=user.invite_code, dailyRank=rank, meters=row.meters if row else 0,
                attempts=row.attempts if row else 0, daily=await scores(ordered.limit(10)),
                friends=await scores(ordered.where(Player.invite_code.in_(following)).limit(50)))


class DailyStart(Race):
    practice: bool = False
    day: int = Field(gt=0)


@router.post("/daily/start")
async def daily_start(body: DailyStart, db: DB, user: User):
    now = utcnow()
    day = day_id(now)
    if body.day != day:
        raise HTTPException(409, "refresh_day")
    ghost = []
    code = body.code.strip().upper()
    if code:
        ghost = await db.scalar(select(ChaseDaily.trace).join(Player).where(
            Player.invite_code == code, ChaseDaily.day == day, *visible()))
        if not ghost:
            raise HTTPException(404, "missing_ghost")
    result = dict(day=day, seed=daily_seed(day), trace=ghost, code=code, ticket="")
    if body.practice:
        return result
    # Serialize first entry on PostgreSQL, then conditionally debit a start.
    await db.scalar(select(Player.id).where(Player.id == user.id).with_for_update())
    row = await db.get(ChaseDaily, (user.id, day))
    if row is None:
        db.add(ChaseDaily(player_id=user.id, day=day))
        try:
            await db.flush()
        except IntegrityError:
            await db.rollback()
            raise HTTPException(409, "retry_start")
    result["ticket"] = new_id()
    changed = await db.execute(update(ChaseDaily).where(
        ChaseDaily.player_id == user.id, ChaseDaily.day == day, ChaseDaily.attempts < 3
    ).values(ticket=result["ticket"], opened=now, attempts=ChaseDaily.attempts+1))
    if changed.rowcount != 1:
        raise HTTPException(409, "no_starts")
    await db.commit()
    return result


class DailyFinish(BaseModel):
    ticket: str = Field(min_length=32, max_length=32)
    ticks: int = Field(ge=1, le=LIMIT, strict=True)
    moves: list[Annotated[int, Field(strict=True, ge=0, lt=LIMIT*4)]] = Field(max_length=LIMIT//3)


@router.post("/daily/finish")
async def daily_finish(body: DailyFinish, db: DB, user: User):
    now = utcnow()
    day = day_id(now)
    row = await db.get(ChaseDaily, (user.id, day), with_for_update=True)
    if not row or row.ticket != body.ticket:
        raise HTTPException(409, "stale_ticket")
    elapsed = (now-row.opened).total_seconds()
    if elapsed < body.ticks/60 - .15 or elapsed > 1800:
        raise HTTPException(422, "clock")
    try:
        meters, trace = replay(daily_seed(day), body.moves, body.ticks)
    except ValueError as exc:
        raise HTTPException(422, "invalid_replay") from exc
    values = {"ticket": ""}
    if meters > row.meters:
        values.update(meters=meters, trace=trace)
    changed = await db.execute(update(ChaseDaily).where(
        ChaseDaily.player_id == user.id, ChaseDaily.day == day, ChaseDaily.ticket == body.ticket
    ).values(**values))
    if changed.rowcount != 1:
        raise HTTPException(409, "already_finished")
    await db.commit()
    return dict(day=day, meters=meters)
