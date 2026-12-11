# First Google Play internal test candidate

Prepared December 8, 2026. User confirmed no prior upload or upload keystore.

Candidate: `Unscrew Wonders` / `com.lunyxinteractivestudios.screwpuzzle`, version 0.9.1, code 7. ARM64, explicit target API 36, non-development Android App Bundle, all 67 configured scenes. Candidate configuration disables test currency/refill and simulated purchases, while retaining rewarded sample ads. Public billing, purchase restoration, live ads and consent/age handling remain pre-release work. The developer's resource configuration and local saves are unchanged; candidate overrides occur in an isolated builder.

Build completed successfully: zero errors, 13 existing SDK-source-list/iOS-plugin warnings. Bundletool validation, upload certificate/signature, manifest identity/version/API, non-debug mode, advertising-ID permission, disabled Firebase Analytics, 16 KB bundle packaging request and all shipped native ELF LOAD segment alignments passed. Receipts: `Logs/PlayInternalVerification.json`, `Logs/PlayInternalBundleValidation.txt`. Compared 412 scene/resource files with zero unintended differences. These are static/build checks, not a physical phone or 16 KB emulator test. The AAB is prepared locally and has not been uploaded to Play.

Build entry point: `.utmp/PlayInternal/build.ps1`; isolated build method `.utmp/PlayInternal/PlayInternalBuild.cs`. Output: `Logs/UnscrewWonders-Internal-0.9.1-7.aab`; receipt: `Logs/PlayInternalBuild.json`. The main source now includes a Settings privacy-policy link to the published policy.

## Signing custody

Upload key: `C:\Users\Sweet\.unscrew-wonders-signing\upload.jks`, alias `upload`. Public certificate alongside it. The directory is restricted to the Windows user and SYSTEM. Password is stored using Windows user-bound DPAPI in `upload-password.dpapi`; it is not included in source, logs or command arguments. This is a local credential store, not a portable backup. Before public release, the owner must save the keystore and password in their secure backup/password manager. Do not post the password in chat or commit signing files. Losing this Windows profile may make the DPAPI password unreadable.

Enroll in Play App Signing. The upload certificate is not necessarily the app-signing certificate used for Play installs. Register the Play app-signing SHA-1 in Firebase and refresh the Firebase config before testing Google sign-in from a Play installation. Never substitute the debug key for the new upload key.

## Upload and phone testing

Create an internal testing release, upload the verified bundle, review Play processing results, add testers and release notes, then roll out to internal testing. No upload or rollout has been performed by the local build script.

The existing debug-signed phone installation cannot normally update to a differently signed Play installation. Do not uninstall or clear its data as a shortcut. Verify server-confirmed saving and arrange a safe separate Android user/profile or other test device before testing Play installation. Existing test balances restored from cloud remain existing balances; disabling grants does not erase them. Use the dedicated reviewer account/fresh profile for economy testing.

Check first launch/tutorial, all collection entries, progression and normal rewards, tools/lives, offline behavior, pause/restart, account sign-in, automatic cloud saving and cancellation of deletion review. Physical fresh-device restoration remains deferred; do not mark it passed. Play processing/pre-launch reports and physical 16 KB environment testing remain separate from local static bundle validation.

Before public release, replace test ad IDs with properly configured live ads, implement and test Google Play billing and purchase recovery with license testers, refresh Data safety/privacy policy for actual billing behavior, and verify reviewer access on a Play-delivered build.
