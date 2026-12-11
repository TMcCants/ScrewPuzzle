# Automatic cloud saving and shared recovery

## Behavior

Optional Google sign-in now initializes at Home startup, so an already connected account can save without opening Settings. Gameplay changes are checked every five seconds, with best-effort attempts on pause/focus. Unchanged confirmed saves are checked against the server at most once a minute. SAVE NOW forces a server check. Settings > CLOUD SAVE shows the last server-confirmed save or a pending/setup/conflict message. Pending work is never presented as a confirmed save.

The shared entry is RESTORE PURCHASES & SAVED GAME. Its recovery screen separates CONTINUE SAVED GAME from purchase information. There are no real-money purchases or purchase restoration in this test build; that is stated on the screen. Live billing and eligible purchase restoration must be integrated before advertising them as available. The existing simulated shop remains a test feature.

A fresh installation that signs into an account with a different cloud save receives CONTINUE YOUR SAVED GAME automatically. It previews the last server-confirmed cloud snapshot, and only explicit confirmation replaces local defaults. Keeping the device cancels restoration and never uploads those defaults over the existing cloud save. Existing played profiles remain protected from replacement; differing local/cloud branches pause saving rather than merge balances or silently overwrite either branch.

## Storage and concurrency

`players/{uid}/backups/latest` contains six fields: schemaVersion=1, saveKind=latest-local-v1, payload, sha256, revision and updatedAt. The payload uses the typed, bounded save envelope already validated by restoration. Revision starts at one and advances one at a time in a Firestore transaction that verifies the expected base. A server-only read verifies the committed revision, digest and timestamp before local acknowledgement. The original initial snapshot remains immutable and is used as a recovery fallback when latest does not exist.

The same Google/Apple UID owner rules protect reads and writes. Listing, deletion, arbitrary paths, invalid envelopes, unsupported versions, malformed hashes, client timestamps and invalid revision steps remain denied. These rules cannot inspect the opaque game's payload or provide server-authoritative anti-cheat guarantees. No production rules are published by automated tests.

The account-scoped local acknowledgement records the confirmed revision/fingerprint and a pending write intent. Intent is saved before any cloud transaction. If a transaction succeeds but the app closes or loses its response, the next server read recognizes that exact pending digest/revision and reconciles it before saving subsequent local changes. A different device advancing beyond that intent causes a conflict instead. Local fingerprints include wallet receipts and purchase/run journals, so equal balances alone are not mistaken for identical progress.

Before a first write intent, the local profile is provisionally reserved to that account. This reservation is not a claim that cloud saving succeeded. It prevents switching accounts during an interrupted/offline first save from copying the profile into another account. Verified binding clears the reservation. Restoration and interrupted-restore recovery honor the effective owner, including a pending reservation; this metadata never enters a cloud gameplay snapshot.

Restoration uses the existing journaled local replacement, preserving the wallet and its receipts together and suppressing fresh-install test grants. After restoring latest, its revision becomes the base for subsequent automatic saves. If the app closes between restoration and acknowledging its revision, the durable restored digest lets saving recover that acknowledgement without restoring inventory a second time.

An existing phone whose local owner was verified by the initial-backup milestone may create its first latest snapshot from its current progress. An unbound played profile cannot overwrite an existing cloud branch automatically. Matching full fingerprints can be acknowledged without replacement or additional rewards. Missing/rolled-back known cloud revisions and account mismatches stop saving safely.

Automatic-save fingerprints include every captured preference, including profile-only changes, and exclude only the snapshot capture timestamp. The fresh-install eligibility check remains deliberately separate and ignores cosmetic changes when deciding whether local gameplay has started.

## Limits and first phone check

The new tested `Firebase/firestore.rules` must be published before the new latest path is accessible. Keep the existing initial-backup rules when publishing the complete file. Until then the build reports that Firebase setup is needed and keeps progress locally.

Install the update over the current phone's installation. Open Settings > Cloud Save and confirm a server save is reported after publishing the rules. Make a small gameplay change and check that latest advances and the stored balances match. Reopen the game to test the persisted account. Use an untouched Android test profile/spare phone for the automatic continue offer; do not clear the main phone's data.

Offline play is retained on the device and retried on a later active session. Force-closing or losing connectivity before acknowledgement cannot guarantee the last action reached the cloud; a new phone receives the last confirmed snapshot. Two-device conflicts currently pause syncing and preserve both branches. There is no automatic currency/tool merge, force-overwrite choice or automatic replacement of a played profile. Apple native sign-in, live purchase restoration and account deletion remain separate launch work.

## Validation

The latest results for 126 unique targeted Unity checks pass across the broad integration, final automatic-save/UI and ownership suites. New cases include profile-only changes, interrupted first-save ownership across account switching and reservation-aware restoration. All 44 local Firestore emulator checks pass: 22 for latest saves/concurrency and 22 for compatibility with the immutable initial-backup rules. No production project was contacted by those emulator tests.

UI checks cover the automatic continue offer, cancellation without uploading defaults, the shared recovery screen's honest purchase status, restore followed by spending and saving, Settings access and server-confirmed status. UI images use fake accounts/fixtures, not proof of a real phone's latest save. The preservation audit verifies 807 baseline files outside the nine intended edits remain unchanged, including board content/artwork. Ten runtime integration files and both account configuration files match the isolated test and build copies.

Receipts: `Logs/AutomaticCloudSaveValidation.json`, `AutomaticCloudSavePreservation.json`, `AutomaticCloudSaveTests.xml`, `AutomaticCloudSaveFinalTests.xml`, `AutomaticCloudSaveOwnershipTests.xml`, `AutomaticCloudSaveRulesTests.json`, `AutomaticCloudSaveInitialRulesTests.json`, `AutomaticCloudSaveAndroidBuild.json`, `AutomaticCloudSaveApkVerification.json`. Publishing rules and the real-phone auto-save/continue test are still pending.

## December 7, 2026 phone acceptance and deletion requests

The user installed the correct automatic-cloud-save APK, observed Saved to your account, then confirmed that completing a new board advanced the save automatically without Save Now. This supersedes the pending phone auto-save acceptance note. Fresh-device recovery remains deferred at the user's request because no spare phone is available.

The user selected manual deletion requests on the free Spark plan, with info@lunyxinteractivestudios.com and www.lunyxinteractivestudios.com as the support details. The request flow, operator checklist, page and test APK are prepared; the updated deletion rules and public request page have not been published by the agent. Firebase CLI publication needs an authorized login. See [Account deletion operations](ACCOUNT_DELETION_OPERATIONS.md). No main-account deletion or billing change was performed.

