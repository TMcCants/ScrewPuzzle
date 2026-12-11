# Optional Google sign-in: first phone milestone

December 6, 2026. The user approved the sign-in/cloud-save sequence. This first milestone adds optional Android Google sign-in while leaving all gameplay data local. **Cloud upload, restore and conflict resolution are not enabled.** Firebase's Firestore rules remain unchanged (deny all client access). The default Standard Firestore database was created through the user's Console walkthrough in `nam5`; this does not itself back up any progress.

## Phone test build

APK: `Logs/UnscrewWonders-GoogleSignIn.apk` (92,432,641 bytes). Package `com.lunyxinteractivestudios.screwpuzzle`, version 0.9.0/code 6, minimum API 25, target API 36, ARM64. Signature verification matches the Dockside Crane debug test APK, allowing an ordinary in-place test update. SHA-256: `9A3307B91DEB4B31D715D72B9460CA303BFDE652C99F139D4F453891C0A6385C`.

Open **Home > Settings > Player Profile > Google Account > Continue with Google**. The Google account chooser requires a physical Android device with the appropriate Google services/account support; the Editor shows an unavailable button and never simulates a real login.

1. Before connecting, note completed boards, current puzzle, coins, unused tools and profile name/icon/frame.
2. Open the account chooser and cancel once. Confirm you can return and keep playing without a changed balance or attempt.
3. Try again, choose the intended Google account and complete consent if requested. The page should show a connected account. Firebase Console > Authentication > Users should contain its Google-authenticated user.
4. Return to the profile/game. Existing local progress, wallet, tools and chosen nickname must remain intact; the Google display name must not overwrite the local profile name.
5. Fully close/reopen the app, then reopen Google Account. Confirm the authenticated account is restored without a new chooser.
6. Sign out and confirm guest play and all local progress remain. Retry sign-in if desired.

Device Google chooser, Firebase token exchange and persisted native-session testing remain pending until the user reports these steps. Do not uninstall or test device-to-device restore to evaluate this milestone: cloud restore is not implemented, and local safety files do not survive an uninstall guarantee.

## Implementation

- Profile adds Google Account without changing the opening sequence or any board design. An unsaved nickname draft survives the trip to the account page.
- Firebase Auth and a small Android Credential Manager bridge handle account authentication. The bridge uses the explicit Google button flow, a cryptographic nonce, request cancellation, generic safe errors and a two-minute chooser timeout. Firebase verifies the Google ID token. Tokens and raw native exceptions are not written to game saves or logs.
- A persistent session processes callbacks on the Unity thread and allows returning to play while the asynchronous flow finishes. Repeated connect/sign-out taps cannot start overlapping operations. Account switching requires sign-out first; provider state is cleared on sign-out.
- Authentication/provider interfaces keep the native Android picker separate from game-state data. Firebase provider linking handles an existing anonymous identity, if one is added later; the current guest mode does not automatically create a Firebase anonymous account. Apple-specific sign-in, Sign in with Apple and explicit cross-provider account-linking UI are future integration work, not verified iOS support.
- Before the first connect attempt, a typed raw snapshot of known local gameplay preferences is atomically saved in `Application.persistentDataPath/AccountSafetyBackup/before-google-sign-in-v1.json`. It includes campaign completion/unlocks, runs, economy/inventory, bonus journals, lives and profile choices. Capturing does not invoke migrations or alter PlayerPrefs. The original safety snapshot is retained rather than overwritten on another login. An unreadable existing snapshot prevents a new connection attempt. This file is a local safety measure; no restore UI or remote recovery is claimed.
- This milestone performs no Firestore read/write and never replaces gameplay values on account connection, cancellation, failure or sign-out. The screen explicitly says cloud saving is not enabled. Test coins, sample rewarded ads and the simulated shop remain in their prior configurations.
- Firebase Analytics native collection is deactivated through manifest metadata because the imported Auth/App dependencies also bring native Analytics. This does not imply no Firebase Authentication or ad SDK data collection. Account deletion, final consent/privacy disclosures and production review remain before public launch.

## Android integration and build fixes

Credential Manager and Play Services adapter are pinned to 1.5.0, Google ID to 1.1.1. A scoped `.androidlib` supplies the Java source set, dependencies and consumer keep rules for the JNI callback. Android minimum API was not raised. The existing EDM 2.1.1 remains the single dependency manager.

`WorkshopFirebaseGradlePaths` fixes the generated local Firebase Maven repository URI by encoding the Windows project directory's spaces. It leaves dependency-manager-owned source templates intact. The isolated builder uses the pre-existing combined Windows/JDK certificate trust store through temporary Gradle properties; TLS verification stays enabled. No machine trust settings or shipped trust store were changed. Build-only trust configuration stays under ignored `.utmp`, outside the main project settings.

Build succeeded with zero errors, all 67 scenes and 13 warnings (remote Android SDK source/manifest fetches and the ignored iOS-only ad plugin). APK inspection confirms both the native bridge and callback interface, Credential Manager and deactivated Firebase Analytics metadata are packaged. Actual Google user authentication still requires the phone check above.

## Verification

All **33 unique targeted checks passed**, using the latest result per case from `Logs/GoogleAccountTests.xml` and `Logs/GoogleAccountFinalChecks.xml`. Sixteen account checks cover backup ordering/integrity, cancellation/retry, empty tokens, initialization/authentication failures, duplicate taps, restored sessions, sign-out/provider-clear failures, raw save preservation, a corrupt snapshot and phone/tablet profile/account navigation. Seventeen existing Home/progression/Recorder/Harp checks also passed. Auth-service unit tests use fakes; UI tests deliberately do not authenticate a real Google account.

Initial fixture failures are retained in the earlier reports. Corrected issues included classifying invalid safety JSON as an I/O failure, entering Play Mode at the top-level Unity test iterator, and using a Home-camera screenshot helper rather than the board-camera helper. No checks were removed or skipped to obtain the final result.

The preservation audit compared 511 prior board/scene/art assets and found all unchanged, including the Harp fix and the Crane. Thirteen integration source/configuration files match the builder. Managed code and account configuration also match the isolated test copy; Android-only Gradle/native support is verified by the APK build and inspection. Receipts: `Logs/GoogleAccountValidation.json`, `GoogleAccountPreservation.json`, `GoogleAccountApkVerification.json`, `GoogleAccountAndroidBuild.json`. Editor previews: `Logs/GoogleAccount-540x960.png`, `GoogleAccount-1280x800.png`.

## Following milestone

After native sign-in feedback, implement a versioned cloud-save envelope, explicit ownership/linking of existing local progress, private per-user rules and tests, transactional synchronization and safe restore/conflict choices. Test offline changes, interrupted writes, two-device conflicts and recovery without duplicating coins/tools. Keep Firestore private until the actual schema/rules are ready and tested. Update account deletion and privacy disclosures before broader release. Add the Play app-signing certificate before testing Play-distributed sign-in; the current Firebase Android OAuth client matches the debug signer only.

Official implementation references: [Firebase Unity Google authentication](https://firebase.google.com/docs/auth/unity/google-signin), [Android Credential Manager Google button flow](https://developer.android.com/identity/sign-in/credential-manager-siwg-implementation).

## December 6, 2026 phone confirmation and backup follow-up

The user confirmed Google sign-in worked on their phone, existing progress remained intact, and connection persisted after reopening. This supersedes earlier pending phone-test notes. The first manual cloud-backup build is now prepared and locally validated; live rules publishing and the first real upload remain pending. See [Initial cloud backup milestone](INITIAL_CLOUD_BACKUP_MILESTONE.md). Automatic synchronization and restore are not implemented yet.


## December 6, 2026 — first phone backup confirmed

The user confirmed that the initial cloud backup worked on their phone. This supersedes the pending first-upload note. Safe restoration is being validated in the next milestone; see [Safe cloud restore](SAFE_CLOUD_RESTORE.md). Automatic saving and cross-device conflict synchronization remain pending.

