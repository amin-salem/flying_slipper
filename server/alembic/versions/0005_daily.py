"""One private daily ticket and best per player and Tehran calendar date."""
import sqlalchemy as sa
from alembic import op

revision = "0005"
down_revision = "0004"


def upgrade():
    if "chase_daily" in sa.inspect(op.get_bind()).get_table_names():
        return
    op.create_table("chase_daily",
        sa.Column("player_id", sa.String(32), sa.ForeignKey("players.id", ondelete="CASCADE"), primary_key=True),
        sa.Column("day", sa.Integer, primary_key=True),
        sa.Column("attempts", sa.Integer, nullable=False),
        sa.Column("ticket", sa.String(32), nullable=False),
        sa.Column("opened", sa.DateTime, nullable=False),
        sa.Column("meters", sa.Integer, nullable=False),
        sa.Column("trace", sa.JSON, nullable=False))
    op.create_index("ix_chase_daily_board", "chase_daily", ["day", "meters"])


def downgrade():
    op.drop_table("chase_daily")
