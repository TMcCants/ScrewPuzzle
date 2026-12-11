> HOLD: The user is reviewing all boards and has deferred releases. This bundle predates the Whac-a-Mole, Dance Arcade, Grand Piano and cross-board accessible-fastener corrections. Prepare one consolidated build after the review; see PENDING_BOARD_REVIEW_BATCH.md.

# Combined version 13 (0.9.7)

Historical bundle: `Logs/UnscrewWonders-CombinedFixes-0.9.7-13.aab` is superseded by pending source fixes and must not be used as the combined board-review update. The user confirmed no release since version 10. Versions 11/12 are superseded; the unpublished Phone-only version 13 bundle was moved to Logs/ArchivedBuilds to prevent uploading the incomplete bundle.

Includes: interactive Radio tutorial and Settings replay; dark teal tutorial panel with cream/gold text; explicit front-facing/occlusion checks for Phone numbers and Countertop Scale numbers; all existing Store products and ad behavior retained. No progression, puzzle recipes, screw counts or saves reset.

Surface-label visibility is shared by the Phone and Scale. The Scale also uses the existing depth-tested, single-sided text shader instead of its original default font material. Labels are disabled when back-facing or behind solid parts of their own model, independently of dynamic font material resets.

Validation: full 114-screw Phone rotation/material-reset check, Phone physical-blocking rotation regression, full 105-screw Scale front/rear/material-reset check: 3/3 passed in Logs/CombinedLabelTests.xml. Front and back screenshots of both models visually inspected. Device confirmation is still needed because no Android device is connected here.

Clarification: the earlier Phone screenshot was from version 10, which did not yet include the Phone changes. Keep the stronger full-model tests and renderer visibility safeguards in this combined update.

Final combined bundle built successfully with 0 errors. Signature, version 13, package, target API 36, BILLING/AD_ID permissions, non-development settings and native 16 KB alignment checks passed in Logs/CombinedFixesVerification.json.
