# Level 32 — Lighthouse / Seaside Workshop

Approved request: add Lighthouse after Sailboat, with mixed colors and more planning; preserve the opening screen and all 31 approved boards. User also requested more test coins.

## Board

Classic ivory/cherry striped tower, navy conical lantern cap with brass finial, Fresnel beacon, mullions, circular balcony, keeper's cottage with a pitched slate roof, entry steps, fog horn and power cabinet on a stone plinth. Reuses the Seaside harbor backdrop. Native Unity meshes and colliders provide actual blocking, with seated screws and contrast rims.

135 screws across 15 assemblies: Lantern Cap 12, Cottage Roof 12, Beacon Assembly 12, Cottage Interior 12, Lantern Frame 9, Upper Tower 9, Lower Tower 9, Balcony 9, Cottage Walls 9, Foundation 9, Entry Steps 9, Beacon Wiring 6, Cottage Mechanism 6, Fog Horn 6, Power Cabinet 6. Same total as Sailboat; difficulty comes from openings, layers, mixed colors and overflow choices. Exactly 27 of each color, 45 orders and at least four colors per assembly. Six matching nearby pairs among 201 evaluated pairs. Positions stagger around tower, roofs, cottage, steps, base and equipment.

Lantern-first and cottage-first solutions use two free trays, no bonuses and at most four waiting screws. Both matching-first preferred-hint simulations also reach four waiting screws. Roof/cap uncover mechanisms; lantern, balcony, walls, equipment and real screws influence access to tower and steps. Saved palette seeds keep their own tray/solution meanings.

Stable ID seaside-workshop-002, unlock after Sailboat (31), next returns to Seaside selector. Existing Sailboat winners unlock directly without replay. All 39 scenes included for ordinary Build and Run.

## Test coins

Unity editor refill request applied: Logs/TestCoinRefillReceipt.json, 10,000 coins confirmed November 20. Internal phone playtest grant marker advanced from v1 to v2 so this update grants at least 10,000 coins once even if the prior build grant was used. Larger balances are preserved, spending still subtracts, and Settings → Refill Test Coins + Tools remains available. Production-disabled settings still disable the grant; rewards/prices unchanged. Unused inventory and runs are preserved.

## Verification

All 28 targeted checks passed: geometry/seating/spacing/physical blocking, two openings and six palettes, full phone direct campaign/replay and tablet hint campaign/replay, controls, saved palettes, actual collection PLAY/unlock navigation, tools/extra-tray persistence and reset, prior-build coin grant upgrade/manual refill/rewards, Home/navigation/music/shared stock and full Sailboat campaign/replay regression. All 314 non-meta runtime/resource/scene files match both test copies and the Android builder; the tablet copy received the final shelf thumbnail after functional testing.

Android build succeeded with zero errors. Internal APK: Logs/UnscrewWonders-Lighthouse.apk, 71,204,739 bytes; SHA-256 9A804C04186608AC4D76359736DD74FA68D6A81CF42529E083B9A9855D8A0A24. Signature matches prior test builds; ARM64, API 25 minimum / 36 target, same application ID and 39 scenes. Thirteen recorded warnings concern existing OnMouse handlers and remote SDK source-list retries.

Preservation audit: 592/598 baseline runtime/resource/scene files unchanged. Six shared integrations add the new board and refresh the internal grant; no approved model, recipe, scene or artwork changed. Final receipts: Logs/LighthouseValidation.json, LighthousePreservation.json, LighthouseCopyAudit.json and LighthouseApkVerification.json. Human device acceptance pending.

## Device checklist

1. Update without uninstalling; confirm at least 10,000 test coins on Home. Existing Sailboat winners can Continue or choose Collections → Seaside Workshop → Lighthouse.
2. Rotate around the tower and cottage. Check seated heads, readable colors, pitched roof, balcony, equipment and reachable screws.
3. Try lantern-first and cottage-first; judge planning with two free trays. Check replay/hints, win reward and selector return.
4. Spend coins on tools/extra trays, leave/resume, rescue/retry. Confirm unused stock persists and attempt expansions reset. Refill from Home Settings if needed.

User device testing passed; Lighthouse approved before Level 33 work began.
