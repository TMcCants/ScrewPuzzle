# Level 31 — Sailboat / Seaside Workshop

User approved the Seaside Workshop lineup and requested Sailboat as Level 31, with mixed screw colors and more planning, preserving the opening and all 30 approved boards.

## Boat and puzzle

Navy hollow hull with an ivory stripe, teak deck/cockpit, white cabin, navy roof, foredeck hatch, canvas main/jib sails, mast/boom, rigging/chainplates, helm, keel and rudder. Real deck openings reveal cabin wiring and a bilge pump. Sail meshes are billowed and double-sided; fasteners sit on their rendered material and boat hardware. The cockpit includes a side-mounted bench fastener with clearance from the helm. Original harbor-workshop background generated for the new collection, stored at Assets/Resources/Art/Workshop/Seaside-Workshop-Background.png. Opening artwork is untouched. New scenes use the existing gentle workshop score; approved collection scores are unchanged.

135 seated screws across fifteen assemblies: cabin roof 12, foredeck hatch 12, cabin interior 12, hatch well 12, main sail 9, jib 9, mast/boom 9, cockpit 9, hull 9, keel 9, rudder 9, cabin wiring 6, bilge pump 6, deck fittings 6, rigging 6. Exactly 27 of each color and 45 three-screw orders. Every assembly has at least four colors. Seventeen matching spatial pairs remain among 295 nearby pairs; no entire part is assigned one color.

Cabin-first and hatch-first authored routes use two free trays, no tools and at most four overflow holes. Each opening has eight starting-color screws and four waiting colors; the interior/well provide the next matches. A first candidate sequence let greedy matching bypass overflow, so the final recipe also requires three/four overflow holes in its two simulated preferred-hint runs. Later choices involve sails/mast, rigging, rudder/hull, keel, cockpit and mechanisms. All blocking uses actual boat geometry and screws, without cages, invisible plates or peeking.

Stable ID seaside-workshop-001 follows Grand Piano. Six saved palette meanings are stable. Even seeds prefer cabin-first hints; odd seeds hatch-first. Persistent inventory, paid/ad reward rules, coins/replay rewards, lives and five-default/eight-maximum overflow are unchanged.

## New collection and preservation

Seaside Workshop unlocks from existing Grand Piano completion; replaying old boards is not required. Its selector currently has only Sailboat. Lighthouse (32), Submarine (33), Diving Helmet (34), Tugboat (35) and Treasure Chest (36) are approved roadmap plans, not placeholder playable levels.

The collection page scrolls to its fifth category and provides a swipe hint. The longer Seaside Workshop heading fits phone and tablet widths. The original first four category positions are retained and the Home footer stays fixed. The new selector/category, background and Sailboat are added independently. All old model, recipe, artwork and scene assets are preserved; shared registration, collection, navigation, HUD and music code only opts the new content into existing behavior. Standard Build and Run includes all 38 scenes.

## Verification

All 22 targeted checks passed using the latest result per case (Logs/SailboatValidation.json). Includes surface seating/spacing and real blocking topology, both four-hole routes, all six palette simulations, full phone campaign/replay and tablet hint campaign/replay clears, live palette resume, category gates/scrolling/PLAY, bonus/extra-tray persistence and reset, phone/tablet controls, Grand Piano full clears and shared navigation/Home/music/inventory regressions. The cockpit clearance fix is included in the final full playthroughs.

Preservation: 575/584 baseline files unchanged; the nine changes are shared registration/navigation/collection/HUD integrations. All old board models, recipes, art and scenes match their baseline. All 309 non-meta runtime/resource/scene files match the two test copies and Android builder (Logs/SailboatCopyAudit.json).

Signed internal Android APK: Logs/UnscrewWonders-Sailboat.apk, 71,056,769 bytes, SHA-256 BF6805F382D32C013BD0066E7A1E44A0AB4DA812C28844E75822A1BE0302F1B4. Build succeeded with zero errors; 13 recorded warnings concern existing OnMouse handlers and remote SDK source-list retries. Package/signature/ARM64/API checks passed. Build and verification receipts are in Logs/SailboatAndroidBuild.json and Logs/SailboatApkVerification.json. Human/device acceptance is pending.

## Device check

1. Update without uninstalling. Use Home Continue for Level 31, or swipe up in Collections → Seaside Workshop → Sailboat. Existing Grand Piano winners should see it unlocked immediately.
2. Check sails, mast, hull, keel and rudder from all sides. Screws should sit on surfaces, colors stay readable and Fit Toy restore the view.
3. Try cabin-first and hatch-first planning with two free trays, then replay/hints. Judge the overflow choices and later rigging/underwater parts.
4. Leave/resume with waiting screws, try tools/extra trays, rescue/retry and completion. Confirm approved collections, progress, profiles and opening remain intact.

## Art provenance

New harbor backdrop generated using the built-in image-generation tool; original retained under C:/Users/Sweet/.codex/generated_images/01a16523-75cb-7623-9d00-b373e410f035/exec-8e4432c1-bc36-47f6-8c3a-4bac0e3d54b3.png. The workspace copy is the shipped resource. Sailboat and its shelf preview are native Unity geometry/rendering.

User device testing passed; Sailboat approved before Level 32 work began.
