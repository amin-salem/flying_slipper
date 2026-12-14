"""Isolate Unity accounts' saves and distance competitions from legacy scores."""
import sqlalchemy as sa
from alembic import op

revision = "0004"
down_revision = "0003"


def upgrade():
    tables = sa.inspect(op.get_bind()).get_table_names()
    if "chase_profiles" not in tables:
        op.create_table("chase_profiles",
            sa.Column("player_id", sa.String(32), sa.ForeignKey("players.id", ondelete="CASCADE"), primary_key=True),
            sa.Column("revision", sa.Integer, nullable=False),
            sa.Column("snapshot", sa.JSON, nullable=False),
            sa.Column("follows", sa.JSON, nullable=False),
            sa.Column("ticket", sa.String(32), nullable=False),
            sa.Column("opened", sa.DateTime, nullable=False))
    if "chase_bests" not in tables:
        op.create_table("chase_bests",
            sa.Column("player_id", sa.String(32), sa.ForeignKey("players.id", ondelete="CASCADE"), primary_key=True),
            sa.Column("period", sa.Integer, primary_key=True),
            sa.Column("meters", sa.Integer, nullable=False),
            sa.Column("trace", sa.JSON, nullable=False))
        op.create_index("ix_chase_board", "chase_bests", ["period", "meters"])


def downgrade():
    op.drop_table("chase_bests")
    op.drop_table("chase_profiles")
