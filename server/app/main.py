"""Flying Slipper game server.

Run locally:   uvicorn app.main:app --reload
API docs:      http://127.0.0.1:8000/docs
"""
from contextlib import asynccontextmanager

from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware

from . import db
from .config import get_settings
from .routers import account, admin, auth, chase, inbox, meta, profile, purchases, runs
from .services.ratelimit import RateLimitMiddleware


@asynccontextmanager
async def lifespan(app: FastAPI):
    s = get_settings()
    s.check_production()
    if s.auto_create_tables:
        await db.create_tables()
    yield
    await db.engine.dispose()


def create_app() -> FastAPI:
    s = get_settings()
    app = FastAPI(
        title="Flying Slipper API",
        version="1.0.0",
        lifespan=lifespan,
        # hide the docs in production
        docs_url="/docs" if s.env != "prod" else None,
        redoc_url=None,
    )
    app.add_middleware(RateLimitMiddleware)
    app.add_middleware(
        CORSMiddleware,
        allow_origins=[o.strip() for o in s.cors_origins.split(",")],
        allow_methods=["*"],
        allow_headers=["*"],
    )
    for r in (chase.router, meta.router, auth.router, account.router, profile.router, runs.router, purchases.router,
              inbox.router, admin.router):
        app.include_router(r)
    if s.env == "dev" and s.chase_store_sandbox and s.bazaar_mode == "fake":
        from .routers.chase_sandbox import router as sandbox
        app.include_router(sandbox)
    return app


app = create_app()
