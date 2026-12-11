# Profile display, piggy bank and ad purchases

Recorded October 30, 2026. User confirmed agreement with the four design directions: selected icon/frame in the puzzle header, extra bonus coins in the purchasable piggy bank without withholding wallet rewards, post-level ads with pacing reviewed, and a permanent/restorable automatic-ad-removal purchase while bonus ads remain optional. These are planned designs; no runtime implementation changed. Prices, detailed bank rules, final ad frequency and release prioritization remain open.

## Requested features

1. Show the player's selected icon on the puzzle screen.
2. Accumulate coins in a piggy bank that the player can purchase.
3. Show an automatic ad after each completed level.
4. Offer a purchase that stops those automatic ads. Rewarded ads for bonuses remain available under their existing rules.

## Agreed direction and remaining details

### Profile icon

Use the selected icon and its chosen frame in a compact header location. Preserve toy space and existing tray/zoom/tool controls. Test long level names, all frame colors, portrait/landscape and safe areas. Profile edits must appear on the next puzzle entry without changing a saved attempt.

### Piggy bank

Agreed: deposit extra bonus coins into the bank while continuing to grant normal spendable win rewards. Do not divert the existing wallet rewards into a paid lock without a separate approved economy decision. Campaign first clears earn 15 and normal replays earn 3. The Car replay pilot now awards 8 for the first completion of each of three distinct new variations, then 3 for later clears of that variation. Completion and award records save together; rewards do not depend on bonus purchases. Car device feedback is pending before extending this to other toys.

Show the bank's actual count, capacity and the real-money amount before purchase. Capacity, deposit amount, eligibility for replays/losses, when purchase becomes available, fixed/variable payout and reset/refill behavior remain decisions. Recommend no fake urgency or misleading discounts.

Treat repeated bank purchases as consumable purchases. Grant coins only after a verified successful purchase; pending/cancelled/failed purchases do not unlock coins. Keep a durable purchase-token ledger so retries, duplicate callbacks and crashes cannot duplicate or lose delivery. Do not reset the bank before confirmed delivery. Define reinstall/device-change recovery for paid balances before selling coins; current local PlayerPrefs and the in-game-spending journal alone are not a complete real-money purchase system.

### Between-level ads

Record the user's requested starting rule: an automatic interstitial after each completed level. Exact pacing is not yet approved for production. Recommended flow: save completion and coin reward, finish a short input-blocked win transition, show a ready/eligible ad at the natural break, then display usable results/Next/Replay controls. Never surprise a player with an ad after Next has started another board.

An unavailable, failed or late ad must be skipped; the player still gets the saved win and can continue. Do not replay a completion ad merely because a results screen or app was reopened. Do not introduce automatic ads on loss, retry, Home return or ordinary resume under this request.

Decide first-level grace, time spacing, whether replay clears trigger an ad, and suppression after a recently watched rewarded ad. Avoid stacking ads. Assess engagement/pacing before locking the every-clear rule for launch. Placement at a natural break is suitable; it does not by itself establish that every possible frequency is a good experience or compliant.

### Remove between-level ads

Agreed: one permanent, restorable non-consumable purchase. Scope: suppress automatic post-level interstitials. Store copy should say that optional rewarded ads remain; avoid an unqualified promise of removing every ad.

Players still choose a rewarded ad when they want that bonus route. Their existing alternative of spending coins, or using an eligible free gift, stays available; buying ad removal does not make bonus ads mandatory. Bonus effects remain immediate and attempt-scoped under existing rules.

Restore the entitlement for the purchasing store account and define offline behavior, pending/cancelled purchases, refunds/revocation and reinstallation. Disable automatic ads immediately after verified entitlement. Do not grant entitlement merely because the purchase sheet opened or closed. Price and any bundles are undecided.

## Dependencies and suggested sequence

1. Profile icon/header design is an independent small UI task.
2. Agree on initial monetization scope, age audience, bank rules, product prices and ad pacing.
3. Prepare business/store/ad accounts, SDK choices, consent/privacy/Data safety work and release/test configuration.
4. Build verified billing, durable reward delivery and permanent-entitlement restoration.
5. Integrate optional rewarded ads and automatic interstitials with the ad-removal entitlement together, using test ads and billing test accounts first.
6. Add the piggy-bank purchase flow on that foundation and test the real economy without unlimited test coins.
7. Complete real-device tests for network loss, cancellations, pending payments, duplicate callbacks, app interruptions, reinstalls and refunds as applicable before public offers are enabled.

Early January 2027 remains a target window. These additions require explicit prioritization against replay/content work and the proposed December feature freeze; recording them does not promise all will ship in the first release.

## Official guidance checked October 30, 2026

- [AdMob recommended interstitial placement](https://support.google.com/admob/answer/6201350?hl=en): use natural breaks; present ads before usable Next/Continue controls rather than surprising players after their tap.
- [AdMob interstitial guidance](https://support.google.com/admob/answer/6066980?hl=en): excessive or surprising ads can harm the experience.
- [Google Play ads policy](https://support.google.com/googleplay/android-developer/answer/9857753): avoid disruptive, unexpected full-screen ads.
- [Play Billing product types](https://developer.android.com/google/play/billing/one-time-products?hl=en): coin purchases are consumable; permanent ad removal is a non-consumable entitlement.
- [Purchase verification and delivery](https://developer.android.com/google/play/billing/security): verify purchases, handle pending states and prevent repeated delivery.

This document supersedes conflicting ad/monetization suggestions in the historical October 20 shared-coins proposal. It does not change runtime behavior or authorize live account creation, payments or publishing.



## November 13 decisions and inventory clarification

The user accepted a focused launch direction: optional rewarded bonus ads first, then paced post-win interstitials together with a permanent/restorable removal purchase. The recommended starting removal price was $3.99 USD; proposed pacing was no automatic ads for the first three levels, then at most every two completed boards with three minutes between full-screen ads and three-minute suppression after rewarded ads. These features are not implemented yet. Piggy bank and coin packs were deferred from the initial recommendation; the user separately proposed $5.99 bonus bundles, whose exact contents and value remain unsettled.

Clarification: unused tool inventory stays with the player until consumed. Only applied effects expire at the end of the attempt. A drill adds one overflow hole, not an extra color tray. Start at five overflow holes and allow three drill uses, reaching a maximum of eight per attempt; unused drills carry forward. User agreed to no visible inventory cap for now. Never silently discard purchased items at a cap. This supersedes earlier interpretations that all unused bonuses expire. Implemented November 14: persistent tool counts and one-time migration, five default/eight maximum overflow holes, three drill uses, and crash-safe grants/debits/returns. All 79 Unity checks and four fresh-process forced-exit recovery cases passed. Android test APK is ready for phone review. See docs/PERSISTENT_BONUS_INVENTORY.md and Logs/PersistentInventoryValidation.json. Live ad/billing SDKs and paid bundles remain separate work.

Advertising research is complete enough to plan an AdMob rewarded adapter with consent gating and test ads, but no SDK/account/IDs have been configured. Intended age audience is still unconfirmed; do not assume a 13+ audience from the discussion. Opening screen and approved boards remain preserved.
