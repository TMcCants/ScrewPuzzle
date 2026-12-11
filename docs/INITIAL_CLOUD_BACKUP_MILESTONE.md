# Initial cloud backup milestone

Prepared December 6, 2026. The user confirmed native Google sign-in, preserved progress and persistent connection after reopening on their phone. This build adds a manual first snapshot; automatic synchronization and restoration are still pending.

## Behavior

CREATE FIRST BACKUP captures the existing save whitelist without migrating gameplay preferences. It first protects the snapshot under the app's CloudBackupSafety directory, then performs a create-only Firestore transaction at `players/{uid}/backups/initial`. Existing snapshots remain unchanged. A server-only read verifies the envelope and SHA-256 before displaying success. Offline failure cannot display a verified save.

The local owner metadata `ScrewPuzzle.Cloud.LocalOwner.v1` is bound after verification. A different account cannot silently upload that bound local profile. Authentication identifiers and owner metadata are excluded from the gameplay snapshot. The five document fields are schemaVersion, saveKind, payload, sha256 and createdAt. The payload digest checks integrity; it is not an anti-cheat mechanism.

## Rules and phone testing

`Firebase/firestore.rules` permits only the matching authenticated Google or Apple user to get or create their initial snapshot. It denies listing, replacement, deletion and all other paths. Version, fields, payload size, digest format and server creation timestamp are checked. These are milestone rules; account deletion must be implemented before public launch.

The live database has not been changed by this work. Publish the tested rules through Firebase Console before attempting the first phone upload. Install `Logs/UnscrewWonders-InitialCloudBackup.apk` as an update, open the account screen and tap CREATE FIRST BACKUP while online. Confirm the verified timestamp and matching document in Firestore. Do not uninstall or clear local data to test recovery: restoration is not implemented yet. New gameplay after this initial snapshot stays local.

## Validation

All 47 targeted Unity checks passed, including backup failures, ownership, retry, server proof and phone/tablet UI. All 22 Firestore emulator checks passed against `demo-unscrew-initial-backup`; production was not contacted. The APK builds successfully and retains the prior debug signer, native Google bridge and Credential Manager. Build warnings remain for SDK source-list fetching, icon deprecations and an iOS-only plugin on Android; zero build errors.

The preservation audit confirms all 208 baseline scene/image assets are unchanged. The only changed baseline files are account session/UI and the guest-account test assertion. The five backup integration source files match both isolated test and build copies. UI previews use fake test accounts and do not prove a real cloud upload.

Receipts: `Logs/InitialCloudBackupValidation.json`, `InitialCloudBackupPreservation.json`, `InitialCloudBackupTests.xml`, `InitialCloudBackupRulesTests.json`, `InitialCloudBackupAndroidBuild.json`, `InitialCloudBackupApkVerification.json`.

The emulator uses a project-local Java 21 runtime; Unity retains its embedded JDK. NPM used Windows system CAs without disabling TLS verification or changing global configuration. No launch flags, board recipes or economy settings were changed.

Next milestones: verify the first real upload, implement safe restore/conflict handling and automatic saving, test two-device and offline recovery, complete account deletion/privacy disclosures, then validate Play-distributed sign-in with the Play signing certificate. Apple registration and native sign-in remain pending.

## December 6, 2026 — first phone backup confirmed

The user confirmed that the initial cloud backup worked on their phone. This supersedes the pending first-upload note. Safe restoration is being validated in the next milestone; see [Safe cloud restore](SAFE_CLOUD_RESTORE.md). Automatic saving and cross-device conflict synchronization remain pending.

