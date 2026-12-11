# Unscrew Wonders — launch-readiness review

Current audit, December 6, 2026: see [Google Play launch configuration audit](GOOGLE_PLAY_LAUNCH_AUDIT.md) and [final bug list](FINAL_BUG_LIST.md). The five collections now contain sixty boards, twelve each; Dockside Crane is phone-approved. The current project includes phone-approved rewarded sample ads and a simulated bonus shop. Older twenty-/twenty-four-board and missing-ad-SDK statements below are historical. The new audit records the actual test flags, signing/package evidence, Play candidate requirements and unresolved reports without changing the current testing setup.

Reviewed November 13, 2026. Review authorized by the user; the optional numerical product targets below remain proposals. These are proposed product targets for discussion, not approved commitments or a certification that the game is ready. Google Play requirements are separate and must be rechecked near submission. Android/Google Play is the initial scope; iOS would need its own review.

## Proposed release window

The user proposed early January 2027. A recommended working date is January 8, approximately ten weeks from October 30; this specific date is not yet confirmed. Readiness and store approval control the actual release. Start LLC/D-U-N-S/account work early because external processing and year-end availability can consume the schedule. November is for business/account preparation and Level 20 feedback; December is for scope decisions, the real economy, device testing, color review, release signing/builds, privacy/listing work and submission. Aim for a December 18 feature freeze, leaving the remaining time for fixes, regression, store review and launch support. Do not assume approval will arrive on a particular date or add unlimited levels before completing these launch tasks.

## Current evidence

- All twenty rebalanced boards have user approval after successful testing. The user explicitly approved the full difficulty curve. Latest Arcade Cabinet verification passed 17 distinct checks; see ARCADE126_BALANCE.md. No opening-screen or board changes are part of this review.
- Physical blocking, two-free-tray solution routes, saved attempts, lives, coin spending and bonus recovery have substantial local verification. This does not replace testing the final whole-game release on real devices.
- Internal test coins remain enabled intentionally: WorkshopPlaytest.json has testCoinsEnabled=true and editorCoinRefill=true. Runtime grants are resource-controlled, so switching off Development Build alone does not disable them. Disable both flags for public release and verify a clean wallet; decide tester-balance migration without silently deleting progress. The current editor build menu creates development APKs with a package suffix and buildAppBundle=false. Release AAB, effective manifest, signing and update/migration remain unverified; old debug-signing records were not freshly certified in this audit.
- Rewarded ads have no live provider configured. Real-money coin purchases/shop are not implemented. In-game spending of earned coins already exists.
- Existing-toy color-variety review remains planned before launch.
- Last recorded October 30: user confirmed no Play Console developer account had been created. Current external setup status is unverified. The intended business sequence is LLC formation, D-U-N-S registration and a Play Console organization account. Formation, D-U-N-S issuance, account verification and production access remain pending. Under the current published rule, the twelve-tester/fourteen-day new-personal-account gate is not expected to apply to that organization route; confirm the actual account's Console requirements once verified.
- User reports substantial difficulty recruiting testers. The sample sizes below are optional discussion targets, not agreed launch blockers. Do not treat recruiting ten volunteers as mandatory; distinguish product-feedback uncertainty from actual store requirements.
- The Car pilot now has three authored replay puzzles with individual screw-color changes, distinct tray orders and different planning on the same approved geometry. All 40 automated checks passed, including free phone/tablet solutions, saved variants, visible milestones and atomic 8/3 rewards. Device feedback is pending. Other boards retain their existing replay behavior; do not rely on replay alone to replace fresh launch content. See CAR_REPLAY_PILOT.md.

## Suggested product gates

| Gate | Proposed pass condition | Evidence |
| --- | --- | --- |
| New-player understanding | At least 8 of 10 first-time testers complete Radio without coaching and understand turning the toy, matching trays and overflow. | Observe independent sessions; record confusion and correct it. This is our proposed target, not a store rule. |
| Enjoyment and return interest | At least 7 of those 10 voluntarily choose another board; a multi-day beta also shows actual return play and useful feedback on why people leave. | Track behavior with a disclosed, appropriate measurement method or tester diary. No retention claim is established yet. |
| Fair, varied puzzles | Every shipping level has a verified solution with two free trays and no purchased bonuses. Complete the pre-launch color-variety review and resolve difficulty spikes, unreadable screws, overlap and unclear physical blocking. | Whole-campaign regression, first-time player feedback and device sign-off. Radio stays welcoming. |
| Reliability and device quality | No open critical bugs: crashes/freezes, lost saves, impossible boards, incorrect lives or missing/duplicate paid rewards. On at least three representative lower-, middle- and higher-performance supported phones, sustain a proposed minimum 30 FPS during a 20-minute play session without disruptive heat or memory failures. | Device matrix; cold start, rotation, suspend/resume, interruption, offline and update/save tests; final regression report. FPS/device/session numbers are proposed internal targets. |
| Real economy and honest offers | Test realistic fresh-player balances with 15/3 rewards and actual bonus prices. Bonuses remain optional for completion. Live ads/purchases must be implemented and tested if offered; otherwise remove unfinished offers from the release. | Multi-day economy trial, successful/cancelled/failed/interrupted ad and payment tests, exactly-once rewards and recovery. No one receives a reward merely for starting an ad. |
| Release configuration | Test-coin grants/refill controls and other test-only features are disabled. Decide how tester-only balances will be handled without silently wiping earned progress. Verify fresh install, update and tester-to-store migration with the intended signing/package setup. | Signed release-candidate checks and a documented save/install plan. Local saves are not currently cloud backup. |
| Content and support | Provide enough approved content for several enjoyable sessions, a clear end-of-content state and an agreed follow-up update plan. Have a support contact, crash-reporting/triage process and hotfix plan. | Beta completion-time data, support/release checklist and next-content plan. There is no proposed arbitrary requirement to have 100 levels. |

## Google Play submission gates

Target API, page-size, app-content and personal-account testing sources were rechecked November 13, 2026. Confirm requirements and account-specific instructions in Play Console before submission.

- Complete developer/account verification and determine whether the account is personal or organization. Personal accounts created after November 13, 2023 require a closed test with at least twelve opted-in testers continuously for fourteen days before applying for production access. Meeting the count/time is not automatic approval. [Testing requirements](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en).
- Prepare an Android App Bundle and Play App Signing/upload-key setup for a new Play app; the current locally signed testing APK is not the store deliverable. [App Bundles](https://developer.android.com/guide/app-bundle), [signing](https://developer.android.com/studio/publish/app-signing).
- Verify the final bundle targets the current required API level. Current documentation states Android 16/API 36 for new phone apps and updates from August 31, 2026. Also verify native/SDK compatibility on 16 KB page-size devices. Do not infer compliance solely from Unity's automatic target setting. [Target API](https://developer.android.com/google/play/requirements/target-sdk), [page-size compatibility](https://developer.android.com/guide/practices/page-sizes).
- Select the intended audience, complete the content rating and ads declarations, prepare accurate listing text/screenshots/icon/support details, and ensure any age-specific obligations match the intended audience. A child helping test does not by itself determine the app's target audience. [Prepare for review](https://support.google.com/googleplay/android-developer/answer/9859455?hl=en).
- Publish an accessible privacy policy and complete accurate Data safety disclosures, including any ad/analytics/crash SDK behavior. Reassess disclosures when SDKs are added. [User Data policy](https://support.google.com/googleplay/android-developer/answer/10144311?hl=en).
- If real-money coin packs or other digital goods ship, use the applicable Play billing route and verify purchase validation, duplicate prevention and interrupted-transaction recovery. Spending only earned in-game coins does not itself require real-money billing. Account for applicable regional program exceptions rather than assuming one universal payment route. [Payments policy](https://support.google.com/googleplay/android-developer/answer/9858738?hl=en).

## Recommended sequence

1. All twenty boards are approved. Finish the shared-system audit, then choose initial monetization scope before expanding the feature list.
2. Prepare a closed beta with new players and representative phones. Start any account-required testing window as soon as the app and Console setup qualify. Keep test-coin access out of economy measurements.
3. Fix beta findings, finish the existing-toy color review, and freeze the intended launch content/features.
4. Verify one final release candidate against all applicable product and store gates, with no critical issues remaining.
5. Launch initially to a limited audience/market with a support and hotfix plan; expand after observing stable operation and actual player behavior. Closed-test compliance, product readiness and business success are separate questions.

Seasonal cosmetics, leaderboards, additional collections and a large shop are optional future features unless explicitly chosen as launch scope. No live accounts, ads, purchases, publishing or production configuration were changed by creating this checklist.


- Disable both testCoinsEnabled and editorCoinRefill in Assets/Resources/WorkshopPlaytest.json before the public release. The automatic editor refill is excluded from batch tests and does not ship in player builds; confirm a clean release profile receives no test wallet grant.


## November 13 audit checkpoints

| Area | Finding and remaining evidence |
| --- | --- |
| Approved content | All twenty boards and difficulty curve approved. Preserve opening screen and board designs. |
| Shared systems | 52 isolated Unity EditMode checks passed, zero failures/skips: lives, bonus recovery, attempt bonuses, profiles/frames, test coins, progression/navigation, purchases, quantities and music. Evidence: Logs/LaunchShared20261113-0.xml (38) and -1.xml (14). Ad tests use a fake provider; no live ad delivery was verified. Desktop tests do not establish Android performance. |
| Test configuration | Both coin flags enabled for internal use. Keep enabled now; disable and verify before release. |
| Production artifact | Project version 0.9.0 / Android version code 6, package com.lunyxinteractivestudios.screwpuzzle, minimum SDK 25, automatic target SDK. API 36 is installed but effective bundle manifest is not checked. Verify ARM64/native 16 KB compatibility, release signing, AAB, clean install and updates. |
| Saves and money | Local PlayerPrefs run/wallet data and bonus journal; no cloud-backup guarantee. Existing coin recovery is not proof of real-money billing validation or restoration. Document uninstall/device-change behavior. |
| Ads and shop | Rewarded provider seam exists; no live provider assignment or ad/billing SDK found. Ads currently unavailable. Piggy bank, automatic post-win ads and permanent removal purchase are approved plans, not shipped features. Decide launch scope, then implement and test or omit unfinished offers from release. |
| Phones | ADB reports zero connected devices. Final Android performance, thermal, OS-kill, update and install coverage remains unverified. |
| Store/business | Current LLC/D-U-N-S/Console status, privacy-policy URL, audience, Data safety, listing and support details require confirmation/completion. |

Recommended next implementation priority: define the launch monetization scope and create a separate production build/configuration path. Do not disable the internal test wallet or change approved toys during this review. No accounts, SDKs, payments, release build or publishing were changed.

### Final phone checklist

- Use a fresh realistic wallet on a separate release-candidate install; check 15-coin first clears, 3-coin ordinary replays, Car discovery rewards, prices and optional bonuses. Keep your existing testing save intact.
- Check cold launch, Back/Home/Next/Replay, level unlocks, profile saves and the end-of-content state.
- Background and force-stop during play, a bonus and completion; confirm saved progress, coins, effects and lives apply exactly once. Confirm five-life cap and fifteen-minute refill while closed.
- Play a sustained session on available lower- and higher-performance phones; record device/OS, loading time, frame-rate/heat issues and tiny or obstructed controls. Desktop portrait/tablet captures do not replace these checks.
- Install an update over the prior candidate with intended package/signature; verify all progress and purchases. Test uninstall/reinstall separately with disposable data and document what is recoverable.

## November 14 local implementation evidence

All twenty-four board designs and the Vintage Arcade collection polish now have user approval. Persistent unused-tool inventory and the eight-hole overflow limit are implemented, with 79 Unity checks and four actual isolated-editor forced-exit/fresh-process recovery cases passing. Tool grants/debits/returns and coin recovery are idempotent; old stock and nine-hole saves migrate with backups. Opening art/startup and all approved models, mounts, recipes and scenes are preserved. The internal APK uses the existing normal package and debug certificate and is signature-verified; production signing, AAB and store readiness remain separate. Current inventory APK still needs phone testing. Internal manual refill now supplies at least three of each tool as well as 10,000 coins; remove playtest configuration for public release. See docs/PERSISTENT_BONUS_INVENTORY.md and Logs/PersistentInventoryValidation.json. This update is local evidence only, not a renewed store-policy or legal review.
