# Safe cloud restore

This milestone restores the existing initial snapshot on an untouched installation. It does not merge played profiles, overwrite an existing played profile, or provide automatic cloud saving. The initial snapshot does not contain play completed after it was created.

## Player flow

Connect the same Google account, open GOOGLE ACCOUNT > RESTORE ON A NEW DEVICE and select CHECK BACKUP. The review shows the server creation time, completed boards, coins and tools. KEEP THIS DEVICE cancels without replacing anything. RESTORE THIS BACKUP explicitly confirms the reviewed snapshot. Home reloads after the replacement to refresh progression and normal journal recovery.

An existing installation is protected, including installations that predate this milestone. A fresh installation is recorded before its first Home initialization and its untouched gameplay baseline is captured afterward. That baseline is never refreshed when the player reopens the app. Starting a board, changing inventory or progressing changes the baseline and blocks restoration. Cosmetic/audio settings do not count as gameplay. A different local owner also blocks restoration.

## Integrity and replacement

The existing owner-only Firestore get permission is sufficient; no new live rules or cloud writes are needed. The read uses Source.Server and verifies the authenticated UID both before and after the read. The initial document must have the supported five-field envelope, bounded payload, matching SHA-256 and a Firestore timestamp. SHA-256 provides an integrity check, not server-authoritative anti-cheat validation.

The payload is checked for valid, bounded JSON, duplicate fields, known keys and correct preference types. Unknown versions and unsupported inventory migrations are rejected. The current wallet and its receipt lists are required. Nested structured records must be JSON objects, with additional checks for progression, runs and lives. Arbitrary preferences, authentication data and cloud configuration cannot be restored.

Values are replaced, never summed or granted through reward APIs. Wallet balances, inventory, receipt lists, saved runs and purchase journals travel together. The save whitelist now also includes the experimental Challenge board's run/attempt/purchase records. Existing initial backups without those optional records remain readable. Normal startup recovery processes restored pending purchases using their saved idempotency receipts. The restored profile receives no fresh-install test grant.

Local gameplay and account identity are checked again at confirmation. Leaving a pending check cancels its review; a late result cannot enable a restore. A local one-time restore marker prevents reusing the initial snapshot after coins/tools have been spent. This is a local recovery safeguard; coordinated play across multiple devices still requires the upcoming synchronization milestone.

## Interrupted replacement

Before edits, an immutable local safety snapshot is written under CloudBackupSafety. A local CloudRestore/pending.json journal contains the verified target, account, digest and original snapshot. The journal is committed before preference replacement begins. Startup completes a valid pending intent before any Home gameplay is built. The restore marker, owner and replaced values are saved before the pending journal is removed. If an interruption happens after saving but before removing the journal, recovery safely repeats the same replacement before gameplay resumes.

A damaged or unreadable pending journal blocks gameplay and presents RETRY. Keep that installation and its safety files for support; do not delete a real pending journal to bypass recovery. A test-only directory and fault hooks exercise interruption paths in isolated profiles and are excluded from Android builds.

## Phone checks

1. Install the new APK as an update on the current played phone. Do not uninstall it or clear its data. CHECK BACKUP should protect that local profile instead of replacing it.
2. Use a spare device or separate test profile with an untouched installation for actual restoration. Sign into the same Google account before playing. Review the original snapshot, cancel once, then check and confirm it.
3. Compare progress, coins and each tool count with the original snapshot. Complete/spend something, reopen the app and verify that another restore is blocked and the newer state remains intact.

The original phone should retain its later progress, and the cloud initial document remains unchanged. Apple native sign-in, automatic saving, full two-device conflict handling and account deletion remain separate launch work.

References: [Firestore server reads](https://firebase.google.com/docs/firestore/query-data/get-data), [owner-based access rules](https://firebase.google.com/docs/firestore/security/rules-conditions).

## Validation

All 49 restore-specific checks pass in `Logs/SafeRestoreFinalTests.xml`: 17 flow checks, 29 storage/receipt/recovery checks and 3 UI checks. Together with the 47 related checks retained from the initial run, the latest result for each of 96 unique targeted checks passes. The initial two UI failures came from NUnit setup rerunning after EnterPlayMode and deleting the baseline that Home had just created. The test now skips that destructive reset when resuming in Play mode; the runtime eligibility policy was not weakened.

Checks include staged/partial/saved restore interruptions, corrupt-journal startup blocking, repeated spending/restoration, fresh-install grant prevention, pending coin refunds, consumed-tool returns, paid win receipts and approved shop bundles with and without existing delivery proof. Phone and tablet UI checks review, cancel, restore, reload Home and verify that a later restore cannot replenish spent balances. UI screenshots use fake accounts and local fixtures, not a real Firestore restoration.

The preservation audit verifies 804 baseline files outside the six intended integration edits are unchanged. This includes board recipes, scenes and artwork. The ten integration source files match the isolated tester and builder. Android verification checks the existing signer, native Google bridge, Credential Manager, the restore classes in IL2CPP metadata and absence of editor-only fault hooks. The current rules file is unchanged; the live cloud snapshot was not modified by these tests.

Receipts: `Logs/SafeRestoreValidation.json`, `SafeRestorePreservation.json`, `SafeRestoreAndroidBuild.json`, `SafeRestoreApkVerification.json`, `SafeRestoreApkFeatureVerification.json`. Device restoration remains a human acceptance check after installing the APK. Automatic cloud saving is still pending.

## December 7, 2026 automatic-saving follow-up

Automatic cloud saving and the shared purchases/saved-game recovery screen are now implemented for the next test build. This supersedes the earlier automatic-saving-pending notes. Publishing the updated rules and actual phone acceptance remain pending. Live purchase restoration is not connected. See [Automatic cloud saving](AUTOMATIC_CLOUD_SAVE.md).

