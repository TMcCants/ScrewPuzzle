# Unscrew Wonders: Google Play launch configuration audit

Reviewed December 6, 2026. Scope: source/configuration inspection and inspection of the existing Dockside Crane APK. No new build, full regression, live-account change or upload was performed. This audit supersedes older launch-readiness statements about the current content count, missing ad SDK and audience decision.

## Name and content

The confirmed public name is **Unscrew Wonders**. Unity's product name, the Android test build menu and the existing APK's application label all use this spelling. No project deletion, new Unity project or package-ID change is needed to correct a display name. The package remains `com.lunyxinteractivestudios.screwpuzzle`. The exact place where the user could not rename something is awaiting clarification; a chat title, Play listing title and installed app label are separate settings.

All five collections contain twelve boards, sixty total. Dockside Crane is now phone-approved: the user confirmed it plays well and feels like a step up from Outboard Motor. Its prior 58 targeted automated checks remain evidence for that build, not a fresh whole-game regression. Reel-to-Reel Recorder's explicit human sign-off remains unrecorded; do not infer approval solely from the completed roster.

## Configuration findings

| ID | Finding and evidence | Next action / gate |
| --- | --- | --- |
| CFG-01 | `Assets/Resources/WorkshopPlaytest.json`: both `testCoinsEnabled` and `editorCoinRefill` are true. Internal coin/tool grants can distort economy testing. | Create a separate Play candidate configuration with both false. Preserve the developer profile. Test a clean wallet/inventory and specify tester-balance migration. Required for realistic economy/public-release testing; unlimited currency is not a universal prohibition on explicitly labelled internal QA builds. |
| CFG-02 | `WorkshopAds.json`: sample rewarded ads enabled, live ads disabled, audience `13+`. Google Mobile Ads 11.7.0 is installed; official sample app/unit IDs are present. Rewarded test ads were phone-approved. | Choose test ads or disabled ads for the first internal Play build. Live serving needs the real account/IDs, consent and age handling, privacy options as applicable, and disclosures. Flipping `liveAdsEnabled` currently disables this test provider; it does not implement live ads. |
| CFG-03 | `WorkshopShop.json`: simulated shop enabled, live purchases disabled. The approved $5.99 bundle contains five of each tool; checkout is a local simulation. No billing SDK is listed in `Packages/manifest.json`. | Hide the simulated checkout in the release candidate, or deliberately retain it only in an explicitly scoped internal simulator test. Real-money checkout requires separate billing implementation and validation. Never present this simulator as a real purchase. |
| CFG-04 | Latest APK is signed with Android Debug. Project custom-keystore use is false, keystore/alias names empty. | Configure an upload key, protect its backup, and use Play App Signing for the Play AAB. Verify the actual uploaded artifact. Do not reuse the debug key as the production identity. |
| CFG-05 | Latest deliverable is an APK. Main editor test menu selects APK, a package suffix and Development options; recent per-board build helpers use the normal package and debug signer. | Add a reproducible Play AAB build path using the agreed package, all 67 scenes, no Development option and explicit test/release configuration checks. Keep the existing APK workflow available. |
| CFG-06 | Project version 0.9.0 / code 6, minimum API 25, automatic target SDK, ARM64 selected. Existing APK manifest confirms API 36 and ARM64. | Select/document the next version code relative to anything already uploaded to Console. Verify API 36 or higher in the actual AAB. Verify all native libraries and bundle-generated APKs on 16 KB devices; current APK API/architecture evidence alone does not prove page-size compatibility. |
| CFG-07 | Current tester APK and future Play install will have different signing identities if using normal Play signing. Local progress is not a cloud-save guarantee. | Test the Play build on a spare device/profile before removing the debug install. Document export/transfer or a separate testing strategy before uninstalling anything. A same-package differently signed app normally cannot update the debug install in place. Do not promise automatic save transfer. |
| CFG-08 | Existing APK requests network, advertising ID/Ad Services, wake lock and foreground-service-related permissions. No wired privacy/support URL was found in inspected prototype scripts. | Audit merged AAB permissions and SDK data behavior; remove unnecessary permissions where supported. Confirm/publicize privacy policy, support contact and in-app privacy access. Complete accurate Data safety, ads, audience and content-rating declarations. No claim is made that SDK data collection is absent. |
| CFG-09 | Current Console account/verification status, uploaded versions, signing enrollment and listing fields were not inspected. Historical plan was an organization account. | Confirm account status and available testing tracks. Begin with internal testing. If the account is a qualifying new personal account, its 12-tester/14-continuous-day closed-test gate applies before applying for production access, not before every internal test. |

The existing APK label is `Unscrew Wonders`, package `com.lunyxinteractivestudios.screwpuzzle`, version 0.9.0/code 6, minimum API 25, target API 36. APK signature/manifest evidence: `Logs/DocksideCraneApkVerification.json`; build: `Logs/DocksideCraneAndroidBuild.json` (zero errors, 67 scenes, 13 recorded warnings). These warnings include remote SDK source/manifest fetches and an iOS-only plugin exclusion; they do not establish a failed Android build. Recheck warnings on the eventual AAB.

## Recommended first Play test build

Use the internal testing track for a signed AAB containing all sixty boards. Recommended initial scope: realistic wallet/inventory, simulated shop hidden, sample rewarded ads either deliberately retained for ad QA or disabled. Live ads, billing and post-win ads are separate launch-scope work; this audit does not silently cancel previously approved plans. Keep gameplay/save behavior and approved board geometry intact.

Before handing it to testers, verify fresh install; Radio/tutorial; all collection entry points; saves/coins/inventory/lives; background/force-stop; no-network behavior; and a documented debug-to-Play install plan. After Play processes the bundle, review its checks and available pre-launch/device reports, then test Play-delivered installation and updates. Fix crashes, lost saves, impossible boards, incorrect rewards or purchase delivery before wider distribution. A full listing/public-release review is a later gate; finish required Console fields for the selected track as they appear.

## Official sources checked December 6

- [Target API requirements](https://developer.android.com/google/play/requirements/target-sdk): current phone-app submission target is Android 16/API 36 or higher.
- [Native 16 KB compatibility](https://developer.android.com/guide/practices/page-sizes): verify native libraries and generated packaging, then test in a 16 KB environment. Do not assume compliance from the Unity version alone.
- [Play App Signing](https://support.google.com/googleplay/android-developer/answer/9842756?hl=en).
- [Testing tracks and new-personal-account requirements](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en).
- [App content and review preparation](https://support.google.com/googleplay/android-developer/answer/9859455?hl=en).

## Immediate sequence

1. Collect/reproduce the user's small issues in `FINAL_BUG_LIST.md` and confirm any outstanding phone sign-offs.
2. Create and review a separate candidate build configuration; decide sample-ad coverage for the first internal test.
3. Prepare upload signing and the AAB, confirm Console/account details and protect current device saves.
4. Run candidate regression and Play-delivered device tests, resolve blockers, then expand testing.
