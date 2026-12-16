# Flying Slipper · 0.59.0 internal review

Only the ARM64 Unity playtest is distributed. No store upload. The package stays
ir.flyingslipper.urp.playtest. Keep the existing app if Android refuses an upgrade.
Never uninstall a tester's only save. Use another device or a separate profile.

## Signing and device gates

For future test uploads provision a dedicated offline-backed-up PKCS12 key using
protected GitHub secrets TEST_KEYSTORE (base64), TEST_PASSWORD (same key and store
password), TEST_ALIAS and TEST_SHA256 (64 hex public certificate fingerprint).
Keep the store key separate. Any partial configuration fails verification. Without
all four settings the temporary debug APK is suitable for fresh installs only.
Require a matching signer across two builds, increasing version code and a real
install -r with preserved wardrobe, coins, missions, settings and cloud revision.
Never include a keystore in the repo, artifact or logs.

On a dedicated test device run bash Checks/device.sh Builds/Flying-Slipper-0.59.0.apk.
Repeat on Android 8 low RAM, midrange Samsung, and recent high refresh ARM64
devices. Test offline launch, account recovery, interrupted race, background,
audio ducking, screen cutouts and airplane mode. Record cold and warm time to
interactive, APK bytes, peak PSS, battery drain and thermal behavior over 20
minutes per preset. Use a frame timeline for 60 Hz and check for sustained drops,
ANRs, Unity errors and crashes. Block rollout for lost saves, broken Persian UI,
payment discrepancies or reproducible crashes. No device results assumed.

## متن پیشنهادی بازار

دمپایی پرنده

با علی از کوچه‌های تهران تا پشت‌بام‌ها بدو، از روی مانع‌ها بپر و از دست مامان و بابا فرار کن! سکه جمع کن، لباس دلخواهت را انتخاب کن و رکورد تازه بزن.

## راهنمای آزمایش خصوصی

لطفاً مدل گوشی، نسخه اندروید، کیفیت تصویر، محل مشکل و مراحل تکرار آن را بفرستید. در تنظیمات می‌توانید آمار محلی را روشن کنید. فقط تعداد دورها، پایان‌ها، خطاها و نسبت فریم‌های کند روی گوشی ثبت می‌شود. با خاموش کردن آمار، این اطلاعات پاک می‌شود. رمز، کد ورود و اطلاعات شخصی را نفرستید.

## Release gates

- Invite only consenting testers after owner approval. No real purchases or ads.
  Review opt-in counters locally. Errors count managed log events only. No raw
  messages, identifiers or telemetry upload. Existing optional online features
  send account credentials, saves, friend codes and run data to the game service.
  Confirm hosting, retention, deletion, support contact, privacy notice and age
  suitability before making a store listing.
- Review the HUD-free Unity editor captures for framing and rendering. At 15 fps
  the three cuts play at actual simulation speed. For a device trailer use adb
  shell screenrecord on a clean test profile, pull the recording and inspect
  every frame for notifications and account details. Capture gameplay including
  Persian HUD with adb exec-out screencap -p. Never substitute concept art.
- StoreSession is an isolated adapter contract. No SDK, key or live placement.
  Before enabling payments, register the approved package and SKUs, connect a
  sandbox provider, reconcile unconsumed orders on startup, bind the backend
  ledger to ChaseProfile and test exact-once credits, refunds and restore.
  The legacy purchases endpoint uses SaveSlot and is insufficient on its own.
  Rewarded ads require opt-in per view, age/privacy review, signed server
  completion and replay protection. Test cancellation, timeout and no-fill.
- Keep production deployment blocked pending the above, approved artwork,
  signed release candidate, current Bazaar console review and owner sign-off.
