# Neighborhood Club • 0.69.0 playtest

## Routes and test plan

- From the courtyard use باشگاه for stories, the family album, trail colors and season tiers. چالش روز also opens the daily route directly. Back from any club section returns to the club, then home.
- Chapter objectives are single-run totals. Finish the chase to save credit. First clears award ten threads. Replaying a cleared episode preserves the clear and only grants ordinary progress. Each chapter opens with a skippable live 3D courtyard scene.
- Start three scored runs in one Tehran day, abandon one and retry another. Attempts are spent on start. Retry from results is free practice. Practice shares the route but cannot improve the daily record. Completing 100 m on three days of a Tehran week grants ten bonus threads. Best and attempts are device-local. Device time is trusted in this offline playtest.
- Share copies just the code and opens the Android chooser with a Persian challenge. A second installation can paste the code and tap کد دوست. Compare both routes and reject yesterday's code. These are informal distances. The existing account league remains separate.
- Run at least 30 m with each runner to reveal the corresponding parents and earn five threads per new family. A qualifying run earns a thread, plus one star and an extra star per 50 m up to ten. Verify equip, remove, relaunch and insufficient funds in the shop. The club save is independent of the legacy cloud snapshot.
- Every 20 stars unlocks a pair of claims. The free track grants four threads per tier. The eight-thread track is a no-payment preview, explicitly activated each season. The quarterly reset clears preview, stars and claims. Purchased colors, threads and family album persist.

## Experiment

Settings → حریم خصوصی enables local diagnostics. Disabling deletes them. Copying is manual. No analytics upload, user ID, ad network or store SDK is included. Each opt-in installation is assigned one of two sizes for the optional five-second in-house promo button after two qualifying runs. It is absent from story and daily results. Closing, backgrounding and elapsed time under five seconds cannot earn the three-thread daily reward. The app does not force an impression.

Use one latest consented JSON export per independent test installation with python3 Checks/cohorts.py exports/*.json. Compare promo starts per eligible result alongside replay and observed return rates. Reopening the promo counts another start. D1, D7 and D30 are calendar-day visits after opt-in. The report excludes windows still open. Voluntary exports introduce selection bias. Do not extrapolate to store retention or forecast revenue from these numbers.

## Release decision

Run Checks/device.sh first with a dedicated ARM64 device. Then run Checks/club_audit.sh with a new local directory for the 17 review frames. Keep personal notifications and accounts off that test phone. Review Persian joins, menu alignment, touch boundaries, back navigation, gesture insets and resume on compact and tall phones. Run Checks/performance.sh for sustained frame time and thermal checks. No device approval is inferred from CI.

Production remains gated on a persistent signer, device evidence, a selected ad provider and billing account, receipt verification and durable entitlements independent of local saves, approved pricing and privacy review. Never migrate preview access to a paid entitlement. Evaluate net receipts after refunds, fees, acquisition and service costs by cohort before scaling. This release is for GitHub playtesting only.
