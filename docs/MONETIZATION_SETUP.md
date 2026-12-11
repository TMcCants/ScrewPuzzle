# Bonus Bundle and Remove Automatic Ads

Approved December 9, 2026: remove the player-facing refill of test coins/tools; retain rewarded ads and Bonus Bundle; add a one-time $4.99 USD Remove Automatic Ads purchase. Automatic ads become eligible after every third completed standard board, on the player's next transition, never during a puzzle. Optional reward ads remain available to paying players.

## Product configuration required in Play Console

| Product ID | Type | US reference price | Contents |
| --- | --- | --- | --- |
| `bonus_bundle_5_each` | One-time consumable | $5.99 | Five brooms, five magnets, five drills |
| `remove_automatic_ads` | One-time non-consumable | $4.99 | Stops automatic interstitial ads; optional rewarded ads remain |

Activate available purchase options and set regional prices in Play Console. The game displays store-localized prices, not the reference prices above. Do not create subscriptions or random-item products. Store setup, payments profile and license testers must be completed before checkout can be tested. Internal-track testers are not automatically billing license testers; confirm Google Play's test-payment indicator before approving any transaction.

Copy the app's Base64 RSA public licensing key into `Assets/Resources/WorkshopBilling.json` under `googlePlayPublicKey`. This is a public receipt-verification key, not the upload signing key or a password. Do not substitute the app-signing SHA fingerprint. Purchase buttons stay unavailable without the key and store products. Do not distribute a configuration-incomplete bundle as purchase-ready.

The owner supplied the public key; its RSA-2048 format was checked and it is included in the built bundle. Version 0.9.2/code 8 is `Logs/UnscrewWonders-Monetization-0.9.2-8.aab`. It built with zero errors and 15 warnings. Signature, package/version/API, non-debug mode, billing and advertising-ID permissions, disabled Firebase Analytics, 16 KB bundle packaging and native ELF alignment passed (`Logs/MonetizationVerification.json`). Build inputs match the final purchase/ad sources and current Firebase configuration. Forty-six distinct selected checks pass, including 39 final-source purchase/cloud checks and a corrected Settings UI regression. Evidence: `Logs/MonetizationValidation.json` and the referenced test XML files. No real/license purchase has been performed. Product activation, license testers and Play-delivered purchase/ad behavior remain unverified. The bundle has not been uploaded by the agent.

Play currently blocks creating products because uploaded version 7 lacks billing permission. Upload version 8 to an internal draft to register billing support, then retry product creation. Stop before rolling out to testers until products and license-testing setup are ready.

## Implementation

Unity IAP 5.6.2 connects to the native Google Play store; the test checkout UI is replaced with real store checkout. Google receipts must validate against the package/public key and include the expected product and purchased state before delivery. Invalid, pending/deferred, cancelled and unknown orders grant nothing. Duplicate bundle tokens are hashed and deduplicated in the same durable wallet write that grants all three tool quantities; full inventory defers the whole delivery. Signed-in bundle delivery requests cloud sync before consumption; guest purchases rely on the local save. Previously consumed bundles are not replayed from store history. Cloud saves carry inventory and receipt hashes.

Remove Ads is a non-consumable entitlement restored from the platform store, not imported cloud data. Store refresh handles the absence of an owned product; offline failure preserves the last checked local entitlement. Local receipt validation is not an authoritative remote refund/chargeback or fraud service. Server purchase validation and global transaction-token ownership remain production hardening work before claiming protection against malicious clients or cross-account replay.

Automatic ads use Google sample interstitial IDs for internal testing and share initialization with the existing conservative rewarded-test provider. A missing/failed ad skips without blocking navigation, no startup/failure ads, no ads on the tutorial board, and no ads while a purchase or rewarded ad is active. Paid ownership never disables the rewarded provider. Live ad IDs, consent and audience compliance remain required before production; this change does not silently enable live ads.

The legacy local simulator backend remains for migration/testing, but has no player checkout UI. Historical saves and tools are preserved. The refill button and startup call are removed, and resource grants/refill flags are false. Existing developer test balances are not erased. Any unused developer-only editor refill command is not shipped in the player.

## Privacy and store checks

Unity IAP 5.4+ introduces purchase, device/installation/session identifiers, technical information and IP-derived country handling. The public privacy policy is updated. Review Play Data safety before promoting beyond internal-only testing (Google exempts exclusively internal-test-track apps from that form). The previous cloud-only purchase-history description no longer fully describes checkout and IAP revenue analytics; revisit User IDs/identifiers, collection optionality and purposes against actual initialization/checkout behavior. Add Other app performance data (collected, not shared, not ephemeral, app functionality/analytics) per the SDK disclosure. Do not claim Firebase Analytics being disabled disables Unity IAP reporting.

Sources: [Unity IAP setup](https://docs.unity.com/en-us/iap/set-up-in-app-purchasing), [receipt validation](https://docs.unity.com/en-us/iAP/receipt-validation), [IAP privacy](https://docs.unity.com/en-us/iap/privacy-and-consent/overview), [Play disclosures](https://docs.unity.com/en-us/iap/privacy-and-consent/google-play-data-safety).

## Required Play-device tests

Use license testers to verify successful/cancelled/deferred payments, repeat bundle purchase, interruption/redelivery without duplicated tools, cloud save of purchased tools, Remove Ads ownership after restart/reinstall with the same Play account, refund entitlement refresh, restore without duplicate consumables, and optional reward ads after Remove Ads. Check automatic ad cadence/failure/return behavior on-device. Apple billing and local validation need a separate platform adapter before the Apple release.
