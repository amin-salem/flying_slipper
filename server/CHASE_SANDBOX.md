# Unity checkout rehearsal

Only use an isolated development database. The test suite creates its own SQLite database.
Run python -m pytest -q with requirements-dev.txt. The sandbox is disabled by default.
It is mounted only with ENV=dev, CHASE_STORE_SANDBOX=true and BAZAAR_MODE=fake.
Never enable it on an internet-facing server. Fixture tokens have no monetary value.

For an authenticated test account, create a Unity hub and save a snapshot first.
POST /v1/chase/sandbox/verify with the current revision, product_id and purchase_token.
Use coins_small, coins_medium or coins_large with unique test-order- fixture tokens.
For rewarded use test-ad-completed- fixture tokens. The five-coin reward is provisional.
On granted or already_granted reload the hub before saving again. Only consume when
the response requests it. Retry conflicts after refreshing. An unexpected account,
SKU or previous grant outside this sandbox must block fulfillment.

This tests atomic updates and retries. The Android playtest does not call this route.
Real fulfillment needs provider authentication, signed ad callbacks, reconciliation
and an authoritative wallet separate from client-controlled snapshot uploads.
