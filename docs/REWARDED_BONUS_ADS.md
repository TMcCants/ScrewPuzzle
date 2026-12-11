# Rewarded bonus ads — internal test integration

Approved scope: optional rewarded bonus ads only. Opening screen and all 36 approved boards remain unchanged. User confirmed no ad account yet and an intended audience of ages 13+.

## Behavior

- Existing bonus dialogs offer coins or an ad when a tool is needed; owned tools continue to work normally. Each extra color tray has its own coin/ad choice.
- Completing the SDK reward event grants one selected tool/use or one selected extra tray. The SDK's advertised amount is not used to multiply the reward.
- Tools use persistent inventory and durable receipts. If the board is closed or retried before the earned tool arrives, that tool remains owned once. Extra trays apply only to the same attempt.
- Closing before earning, failed shows and unavailable ads grant nothing and charge nothing. Cancelling a broom rescue ad leaves the rescue choice open without losing a life; explicitly ending the attempt still loses a life.
- Five starting overflow holes, eight maximum, drill before overflow fills; all existing prices and gifts retained.
- One ad presentation at a time. Gameplay and game audio pause during presentation and restore their previous states on dismissal/failure. Earned rewards are saved on the reward callback rather than waiting for dismissal.
- Loading failures retry after 30 seconds; successful presentations preload the next ad. Cached ads refresh before one hour. Late callbacks from timed-out loads cannot replace a newer request.

## SDK and configuration

Google Mobile Ads Unity plugin 11.7.0 and Unity External Dependency Manager 2.1.1 are pinned as official local package archives under Packages. These archives were downloaded with normal HTTPS certificate validation; hashes match their registry metadata. This avoids this machine's Unity Package Manager certificate-chain error without disabling TLS checks.

`Assets/Resources/WorkshopAds.json`: testAdsEnabled true, liveAdsEnabled false, intendedAudience 13+. Any liveAdsEnabled true configuration currently disables this provider: live serving is deliberately not implemented without account IDs and privacy setup.

Only Google's sample app IDs and rewarded sample unit IDs are used. Android rewarded unit ends /5224354917; iOS /1712485313. The SDK integration starts when a bonus choice is opened, leaving opening-screen behavior unchanged. Interactive Unity uses Google's SDK placeholder; batch tests opt in explicitly. The placeholder canvas renders above the game dialog.

Official docs: https://developers.google.com/admob/unity/quick-start and https://developers.google.com/admob/unity/test-ads . The rewarded guide's current inline unit example differs from the format-specific test-ID table; this implementation follows the table's rewarded IDs.

Conservative test request: PG content rating and under-age-of-consent treatment. This is not a production audience/consent implementation. Before live release: create ad account/app/rewarded unit, configure consent/privacy messages and applicable age handling, provide a privacy-options entry when required, replace sample IDs, verify store disclosures and test live configuration on registered test devices. No automatic interstitials, banners, paid bundles or billing are included in this change.

## Verification

- Logs/RewardedAdsTests.xml: 36/36 bonus, inventory, eight-hole, crash recovery and callback checks passed.
- Logs/RewardedAdsRegressionTests.xml: 17/17 Home/navigation/Seaside controls and configuration/session checks passed.
- Logs/RewardedAdsSdkTests.xml: official SDK Editor placeholder cancellation then earning a tray, duplicate prevention, audio/time restoration and saved tray on return passed. Early dismissal invokes the SDK placeholder close listener while its close button is hidden; native back/close behavior still requires phone testing.
- Native Android playback/network and operating-system process termination require device testing; no phone was connected during automated verification.

## Phone checklist

1. Open an extra tray's bonus dialog; wait for the ad to load, then choose WATCH AD. Confirm one tray opens and coins stay unchanged.
2. With tool stock at zero, try an ad for a magnet and drill; each applies once. Test a broom ad when overflow fills.
3. Close an ad early if allowed: no reward, coin charge or life loss. Try again and complete it.
4. Turn off the network; coins/owned tools and NOT NOW still work while ads are unavailable. Reconnect and allow a retry.
5. Background and return during an ad; check audio, controls and the one earned bonus. After earning, force-close and relaunch: the bonus/effect should be present once.
6. Check that an extra tray and extra overflow holes reset on a new attempt, while unused inventory carries forward.

## Build and preservation

All 46 distinct automated checks passed. Signed APK: Logs/UnscrewWonders-RewardedAds.apk; 82,621,828 bytes; SHA-256 102A8D467BDCC53D517A37BB9F29560756A8AEAB47B24D973F009CCD09C53AE8. Same app ID/debug signing certificate, version 0.9.0/code 6, ARM64, API 25/36, all 43 scenes. Manifest includes Google's AdActivity/initialization provider and the official sample app ID. Build succeeded with zero errors; 13 warnings are twelve existing source-list fetch warnings plus the SDK's ignored iOS xcframework on Android warning.

Android dependency prefetch used a temporary Java trust store combining existing Windows roots with JDK roots; verification stayed enabled. No machine-wide certificates/JDK changes. Trust files/options remain in ignored .utmp only, not game source.

683/684 pre-existing script/resource/scene/meta baseline files are unchanged; only WorkshopBoosterHud.cs changed to connect preparation/status. All 337 non-meta runtime/resource/scene files match both test copies and the builder. See Logs/RewardedAdsPreservation.json, RewardedAdsCopyAudit.json and RewardedAdsApkVerification.json.

User phone testing passed; rewarded bonus test ads approved before starting the bonus package test shop.
