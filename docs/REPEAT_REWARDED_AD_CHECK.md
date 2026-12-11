# Repeat rewarded-ad investigation

Tester report: one broom ad was used, then another could not be used on the next board.

Findings: there is no once-per-player or once-per-board rewarded-ad limit in WorkshopRewardedAds or WorkshopGoogleRewardedAds. The persistent provider releases the shown ad and loads another after dismissal. Each deliberate request gets a unique receipt; duplicate callbacks for that same request cannot award twice.

A separate UI condition can look like an ad limit: Broom Booster is disabled when the holding/overflow rack is empty. Its use effect has nothing to clear on a fresh board. Watch Bonus Ad is also currently gated by that effect being eligible. Need tester clarification: was the Broom button grey, the ad button unavailable, or an error shown? Do not assume which one occurred.

Regression: extended the official Google SDK Editor-placeholder integration test to cancel, earn, reload, change boards, earn a second deliberate reward, close it and verify readiness again. All 9 SDK/session checks passed in Logs/RepeatRewardedAdTests.xml. This is Editor SDK coverage, not proof of the tester's Android device/network behavior.

No rewarded-ad runtime behavior, automatic-ad cadence or automatic bonus grants were changed by this investigation. The tutorial and Phone rendering update remain independent.

Tester clarification: the user confirmed that another ad became available and they successfully watched it and obtained the bonus. No repeat-ad runtime fix is required.
