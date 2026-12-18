# Unscrew Wonders first production release

Owner requested both stores on December 17, 2026 and confirmed device testing passed with no blocking issues.

## Current store state

- Google Play: production draft `14 (0.9.8) - First production release` saved with the existing tested version 14 AAB. No blocking release validation errors; two diagnostic warnings for mapping/native symbols. Not submitted. Owner explicitly selected keeping the existing 177 countries plus rest of world. Replace the sample-ad version 14 draft with the verified production candidate before submission.
- Apple: version 1.0 remains Prepare for Submission, no selected build. Only uploaded build is tested 0.9.8 (1). Public description, keywords, support URL, screenshots, categories, rating and privacy setup remain incomplete. TestFlight approval does not represent App Store production approval. Browser sign-in requested; API read access works.
- Owner selected live ads before launch. AdMob account created under lunyxinteractivestudios@gmail.com with explicit acceptance of the displayed terms and United States payment country; owner confirmed no duplicate account and completed the payment profile. AdMob subsequently stopped showing the incomplete-payment banner. Apps and four ad units are created; app readiness reviews still require store linking and completion of Google's review.
- Owner selected excluding France from Apple production. No production rollout has been started.

## Live ads and age choice

Owner approved adding a local 18-or-older question. Under-18 and skipped answers receive no ads. Do not collect birthdays or include the choice in cloud saves. Live inventory requires adult confirmation plus UMP CanRequestAds. Editor previews use sample ad units. Invalid/conflicting live configuration fails closed. Privacy options are available from Settings. Remove Automatic Ads purchases are disabled when the player's age choice already keeps ads off.

Owner's highest-priority post-launch enhancement is ad serving for eligible teen players, with appropriate regional privacy/age protections. See the first enhancement under Current work in ROADMAP.md. Adult-only ads remain the current release behavior.

| Platform | App ID | Rewarded | Interstitial |
| --- | --- | --- | --- |
| Android | ca-app-pub-7868682448757938~1267858248 | ca-app-pub-7868682448757938/5262943575 | ca-app-pub-7868682448757938/5945469851 |
| iOS | ca-app-pub-7868682448757938~3099814666 | ca-app-pub-7868682448757938/3357322192 | ca-app-pub-7868682448757938/2886035555 |

Published AdMob messages: European privacy choices (both apps, consent/refusal/manage choices), US state privacy choices (both apps), and iPhone IDFA explainer (iOS only, neutral permission wording). iOS build adds the ATT usage description and framework; UMP precedes Mobile Ads initialization. Denying tracking does not prevent playing.

Hosting-only publication succeeded on the existing dedicated unscrew-wonders-deletion site. Privacy policy now distinguishes production 1.0's local age choice and iPhone's local-only functionality. Added game support landing page and app-ads.txt. HTTPS policy and publisher ID verified. Store developer/support website still needs setting to this game site so the app-ads.txt file can be discovered.

Automated checks: 8/8 focused checks passed, including local age eligibility, skip/younger choices, exclusion from cloud saves, invalid configuration, sample inventory in Editor and existing reward cancel/earn/audio recovery. Receipts: Logs/UnityTests/20261217-195706-33b14653/privacy-results.xml. Native candidate builds and verification are still in progress; these checks do not establish native consent form or ATT behavior.

## Store copy

Existing Google description, verified in Console:

Discover what’s holding each creation together in Unscrew Wonders. Rotate detailed 3D objects, find accessible screws and match their colors to collection trays. Plan your removal order and manage your holding rack as each layer reveals another part of the puzzle.

Explore themed collections including Toy Shop, Retro Diner, Vintage Arcade, Music Room and Seaside Workshop. From musical instruments to seaside machinery, each collection introduces more intricate constructions and new planning challenges.

Replay completed boards with fresh color layouts and use optional tools when you want a helping hand.

Proposed iOS subtitle: Layered 3D screw puzzles

Proposed iOS keywords: screw,puzzle,3d,relaxing,logic,toys,arcade,music,collection,unscrew

Proposed first-release notes:

Welcome to Unscrew Wonders! Explore 3D screw puzzles, complete the guided tutorial, and build your collection. Includes clearer screw placement, improved board visibility, and puzzle fixes from testing.

## Launch sequence

1. Ad and territory decisions resolved; configure live ads and privacy messages (done).
2. Produce and verify production candidates if configuration changes. Keep original developer workspace and user saves intact.
3. Update Google draft to the final candidate and chosen regions; review all pending declarations and listing claims.
4. Complete Apple public listing and assets, select a version-matching build and territories, finish review metadata.
5. Submit each store for production review under the owner's authorization and record observed final statuses.
