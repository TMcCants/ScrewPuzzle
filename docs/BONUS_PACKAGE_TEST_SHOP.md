# Bonus bundle — test shop

Approved bundle: $5.99 USD, five brooms, five magnets and five drills. This phase is a local test checkout only: no real money, store connection, card details or billing SDK.

## Player flow

Home → BONUS SHOP → TEST PURCHASE → test checkout. The shop shows all three quantities, price and current inventory. Checkout repeats the contents and states that nothing will be charged. Testers can complete, cancel, simulate a payment failure, or leave and resume later.

Completion adds five of each tool to persistent inventory. No coins are deducted. Unused tools remain owned; using one affects only the current board attempt. The existing five-to-eight overflow-hole limit, drill timing, two additional color trays, tool prices, free gifts and optional rewarded ads are unchanged.

The bundle does not contain extra color trays, coins or ad removal. It can be purchased repeatedly in the simulation, with each distinct successful order adding another five of each tool.

## Recovery

- Starting checkout saves a pending order. Leaving/relaunching preserves it without granting tools.
- Confirming saves approval before inventory delivery.
- All three inventory increases and the durable receipt commit in the same economy JSON write.
- Startup retries approved deliveries; a repeated callback or retry after inventory delivery cannot grant the same order twice.
- Cancelled/failed orders and callbacks for older orders cannot deliver tools.
- If an inventory count would exceed the integer limit, the entire approved package stays pending; no partial package is delivered.

This local simulation cannot verify a real store transaction. Store-provided localized prices, payment processing, transaction validation/acknowledgement, pending store payments, refund policy and account/device entitlement handling belong to the later billing integration.

## Configuration

Assets/Resources/WorkshopShop.json explicitly enables the test shop. Missing/disabled configuration hides it. Setting livePurchasesEnabled true also disables this simulator; there is no path to charge money in this build. Before launch, disable the simulator and replace it with the approved real store flow.

The opening sequence and all 36 approved board designs/placements/colors are preserved. Only Home/shop access, shared inventory delivery and reuse of existing tool glyphs change.

## Phone checklist

1. Open BONUS SHOP from Home. Verify $5.99 USD, five of each tool and the no-real-payment notice.
2. Complete a test purchase. Every tool count increases by five; coins stay unchanged. Repeat with a new purchase and confirm another five of each.
3. Cancel and simulate failure: counts and coins stay unchanged.
4. Leave checkout, fully close the app, then reopen and resume. No tools arrive until confirmation.
5. Confirm a purchase, fully close and reopen. The tools should remain present once.
6. Use a purchased drill, then restart or finish the board. Extra holes reset; unused tools remain owned.

Testing uses isolated Unity preferences. Internal test coin/tool refill remains available independently and is not part of this bundle.

## Verification and build

All 50 distinct checks passed: 18 bundle/Home/UI checks and 32 existing inventory, bonuses, recovery, rewarded SDK placeholder and navigation checks. Phone/tablet pointer interaction, text fit, cancellation/failure, duplicate completion, leaving/reloading checkout, saved inventory and drill use/restart passed. Rendered phone/tablet shop and checkout screens reviewed in Logs/BonusPackage. Recovery checks simulate durable approval and a crash after wallet delivery before acknowledgement; native app termination remains part of phone testing.

Signed APK: Logs/UnscrewWonders-BonusPackage.apk; 82632066 bytes; SHA-256 C60EC52295858AA89B4A94E59817EC4443BFF05FA4FC7294A49E153ECC81B612. Build: Succeeded, errors 0, warnings 16. Existing app ID/debug certificate and version 0.9.0/code 6 retained; ARM64, API 25/36, all 43 scenes. The 16 warnings comprise twelve Android SDK source-list fetch warnings, the ignored iOS SDK plugin on Android, an existing OnMouse handler notice and two deprecation warnings for the unchanged rewarded-ad age flag. No shop compilation errors occurred; updating the ad age-flag API remains SDK cleanup before launch.

687/690 baseline script/resource/scene/meta files are unchanged. The three shared changes are Home shop access, atomic package inventory delivery/startup recovery, and making the existing tool glyph helper available to the shop. Opening artwork/startup behavior and all 36 board models/recipes/positions/colors are unchanged. All 340 non-meta runtime/resource/scene sources match both test copies and builder. Evidence: Logs/BonusPackageValidation.json, BonusPackagePreservation.json, BonusPackageCopyAudit.json and BonusPackageApkVerification.json.

