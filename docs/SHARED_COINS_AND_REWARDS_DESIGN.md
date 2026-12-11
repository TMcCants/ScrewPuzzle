# Shared coins and rewards — design proposal
Historical proposal: several values and the no-automatic-ads suggestion below have been superseded. Use [the current roadmap](ROADMAP.md) and [the October 30 monetization/profile plan](MONETIZATION_AND_PROFILE_PLAN.md) for current requested features and open decisions.

Date: 2026-10-20
Status: proposed playtest design; no billing, ads or gameplay changes implemented.
Game name remains provisional. Existing phone-tested puzzle layouts remain the baseline.

## Player experience
One visible coin balance on Home and in the booster sheet. Earned coins and purchased coin packs spend identically across hints, bonus color trays, Sweep and Drill. No separate paid gems or confusing exchange rate. Player name stays in Settings. Store entry can be introduced when there is useful functionality; no nonfunctional purchase buttons.

Every board remains solvable with two free three-hole color trays and no booster. Two additional trays start covered. Offers clearly state their effect and duration before a player spends.

## Starting values for playtesting, not final retail pricing
| Item | Coins | Rewarded-ad alternative | Effect |
| --- | ---: | --- | --- |
| Hint | 20 | One completed rewarded ad | Reveal one accessible matching screw and orient the toy; player removes it |
| Extra color tray | 60 each | One completed rewarded ad per tray | Open one covered tray for the current run |
| Sweep | 80 | One completed rewarded ad | Clear all screws currently held in the temporary holding rack |
| Drill | 60 | One completed rewarded ad | Add one temporary holding hole to the shared holding rack for the current run |

Proposed earning: 100 welcome coins once per player profile; 40 coins for first completion of each board; 10 for a completed replay, once per board per UTC day. Five boards provide 200 first-clear coins. These amounts are hypotheses for testing, not a promise of balanced monetization. Existing completion records must not suddenly generate retroactive rewards without an explicit migration decision.

No automatic ads after a win or failure. Watch Ad is an explicit choice and displays the specific reward. If an ad is unavailable, say so and leave normal play accessible. Declining an offer costs nothing. Coin packs will be Small / Medium / Large as design placeholders; quantities, prices and sales copy wait until playtesting and store integration.

## Effect rules
Hint: check for a useful target before offering payment/ad. If none exists, explain why at no cost. One use starts one highlight. Busy, won or transitioning boards cannot consume a hint.

Extra tray: preserve the current assigned-color/queued-order behavior. Duration is this run, including quit/resume; restarting or starting another board resets it. Disable when no useful queued order remains. State this duration in the offer.

Sweep: clears only screws already in the temporary holding rack, never attached screws or partially filled color trays. Credit cleared screws exactly once against their outstanding color orders; preserve remaining demand and completion accounting. Disable if the rack is empty. This accounting needs implementation and tests before any paid offer.

Drill: adds one neutral hole to the shared five-hole holding rack for this run. It accepts any color, follows the rack's automatic transfer rules, and does not change the three-screw color-tray requirement. A proposed cap of two extra holes needs playtesting. Show the additional socket and exact duration before spending.
Restart confirmation mentions loss of run-only boosts; previous spending is not reversed by restarting. Resume preserves tray unlocks, holding holes, swept credits and the randomized layout.

## Spending and reward integrity
- Validate eligibility and sufficient funds before debit. Explicit Spend 20 coins / Watch ad labels; no ambiguous Continue button.
- Disable repeated requests while a transaction/ad is pending.
- Each purchase, ad reward, spend and first-clear reward has an idempotency key.
- Persist wallet changes and delivered effect together, or recover from a durable pending transaction after interruption.
- Cancelled/failed ads grant nothing and debit nothing. Use the provider's verified reward callback, not merely ad closure.
- If a completed ad cannot deliver its effect due to an interruption/state change, retain a single pending entitlement for that effect instead of losing or duplicating the reward.
- Restore existing save formats before introducing versioned wallet and booster saves; never silently reset a valid run.
- Local test coins are development-only. Real-money balances need a defined account/recovery model and verified purchase processing before launch; plain PlayerPrefs alone is not a sufficient purchase ledger.
- Offline ordinary play remains possible. Rewarded ads/purchases report availability accurately. Define cross-device balance behavior before selling packs.

## Implementation order
1. Build a development-only wallet and transaction layer, balances and reward journal, with first-clear/replay rewards and migration tests.
2. Gate the existing Hint and bonus-tray preview behind a shared offer sheet; use clearly labeled simulated rewards in development only.
3. Implement Sweep with explicit remaining-order accounting and save/recovery tests.
4. Prototype Drill's extra shared-rack hole and verify it genuinely helps without changing match-three rules.
5. Playtest earning/spending and adjust amounts. Verify two-free-tray routes remain solvable across every layout.
6. Add verified rewarded ads and store billing only after recovery/account rules and provider configuration are ready.

## Acceptance checks
- First-clear, replay daily limits and welcome grant cannot duplicate on relaunch or repeated callbacks.
- Insufficient balance, unavailable ad, no useful hint, empty Sweep, already-open tray and exhausted Drill cause no debit.
- Cancel and double-tap paths never spend twice; interrupted delivery recovers once.
- Save/resume preserves all purchased run effects and exact puzzle state.
- Sweep on partial orders and Drill across color changes preserve screw totals and permit completion.
- Two-free-tray solutions still pass on all five toys, with no compulsory ad or purchase.
- Existing completed-player migration preserves progress without granting unintended duplicate currency.


