# Firebase setup: Unscrew Wonders

Current milestone: see [Optional Google sign-in phone milestone](GOOGLE_SIGN_IN_MILESTONE.md). Auth/Firestore imports and refreshed Android OAuth configuration are verified. The first optional Android sign-in test APK is built and signature-verified, with 33 targeted checks passing. Actual device Google sign-in remains pending; cloud synchronization and restore remain disabled. The Standard `(default)` Firestore database was created in `nam5` with production-mode deny-all rules and no scheduled backups. Historical setup steps below describe earlier states.

December 6, 2026. User approved optional Google sign-in and cloud saving before launch, with an Apple release in scope. Guest play, account linking, local/offline saves, cloud restore, conflict handling and deletion/disclosures remain implementation work. No working cloud backup or sign-in is claimed yet.

## Configuration

Google provider follow-up, December 6: the user enabled Google and registered the verified debug APK SHA-1 `AB:AC:D8:89:20:7D:88:9D:1E:61:97:50:3B:58:C2:B6:9C:28:BD:88`. The refreshed download contains one web OAuth client and the matching Android OAuth certificate hash for the correct project/package. Backed up the older Unity configuration under ignored `.utmp/FirebaseConfigBackups` and replaced `Assets/google-services.json` with a byte-verified copy. Receipt: `Logs/FirebaseGoogleConfigurationVerification.json`. This supersedes the initial missing-OAuth observation below. Google Play app-signing fingerprint, native sign-in implementation and cloud saving remain pending.

- Firebase project: `unscrew-wonders`.
- Android package: `com.lunyxinteractivestudios.screwpuzzle`.
- `Assets/google-services.json` was parsed, checked for the matching Android client/app ID and API-key presence, and copied byte-identically from the user's studio folder. The inspected configuration contains no web OAuth client yet; enable the Google provider and add the required certificate fingerprints, then download the refreshed configuration.
- Apple registration/configuration is pending confirmation of the intended iOS bundle ID. Register it in the same Firebase project.

## SDK inspection

The user downloaded `firebase_unity_sdk_14.2.0.zip` to their OneDrive Desktop studio folder. ZIP entries and both selected gzip/tar Unity packages were read successfully. The bundled README/version manifests report 14.2.0, consistent with Google's published November 19, 2026 release. This is structural/version inspection, not an independent publisher-signature verification.

Extracted without changing the Unity SDK installation:

- `C:/Users/Sweet/OneDrive/Desktop/Lunyx Interactive Studios/Firebase-14.2.0-Selected/FirebaseAuth.unitypackage`
- `C:/Users/Sweet/OneDrive/Desktop/Lunyx Interactive Studios/Firebase-14.2.0-Selected/FirebaseFirestore.unitypackage`

SHA-256:

- Auth: `498d57b9e33e5f9eec25c8904e85dfd534de15b86449673492a48161c5387741`
- Firestore: `8f08ae576894d8770ceb6f6986cbbac730b186d59bfc9d7e563cefa960650b6e`

Each selected package has 85 pathname records, including 14 ExternalDependencyManager assets (bundled version 1.2.190). Preserve the existing UPM External Dependency Manager 2.1.1, which is used by ads and whose inspected source/documentation supports Swift Package dependencies. Exclude `Assets/ExternalDependencyManager` from each import instead of installing a duplicate. Keep the Firebase assets selected. Shared Firebase App components appear in both packages; Unity's import flow should handle those common assets.

Unity version is 6000.3.23f1, above the SDK's published Unity 2022 LTS minimum. Android minimum API 25 exceeds the SDK's documented minimum 24. Runtime compatibility, Android dependency resolution, compilation and device builds have not yet been tested for Firebase. Apple support still requires separate build/device verification; the SDK dependency XML declares Swift Packages for Firebase iOS 13.2.0.

The selected packages' App/Auth Android dependency XML also declares native `firebase-analytics:24.0.0`. Do not assume omitting the standalone Analytics Unity package proves no SDK data collection. Check the resolved build, initialization/collection settings and disclosures before release.

Inspection inventory: `Logs/FirebaseSdk14.2.0Inspection.json`. No SDK packages were imported and no board, save or economy setting was changed during this inspection.

## Next step

Import follow-up: the user imported Auth and Firestore with no reported red Console errors or dependency prompts. Filesystem verification confirms both managed SDK DLLs, Firebase App, their dependency XMLs and the Android configuration are present. This confirms imported files, not a successful Android build, native dependency resolution or working cloud saves. Google provider configuration and runtime integration remain pending.

Import Auth first through Unity's Assets > Import Package > Custom Package dialog, excluding ExternalDependencyManager. Then import Firestore with the same exclusion. Inspect Console/dependency results before connecting runtime features. Configure Firebase Authentication, the Google sign-in token acquisition path and a protected Firestore database as separate steps. Firebase Auth alone does not provide the platform account picker or implement save synchronization.

Official references: [Unity setup](https://firebase.google.com/docs/unity/setup), [Unity release notes](https://firebase.google.com/support/release-notes/unity).

## December 6, 2026 phone confirmation and backup follow-up

The user confirmed Google sign-in worked on their phone, existing progress remained intact, and connection persisted after reopening. This supersedes earlier pending phone-test notes. The first manual cloud-backup build is now prepared and locally validated; live rules publishing and the first real upload remain pending. See [Initial cloud backup milestone](INITIAL_CLOUD_BACKUP_MILESTONE.md). Automatic synchronization and restore are not implemented yet.


## December 6, 2026 — first phone backup confirmed

The user confirmed that the initial cloud backup worked on their phone. This supersedes the pending first-upload note. Safe restoration is being validated in the next milestone; see [Safe cloud restore](SAFE_CLOUD_RESTORE.md). Automatic saving and cross-device conflict synchronization remain pending.


## December 7, 2026 automatic-saving follow-up

Automatic cloud saving and the shared purchases/saved-game recovery screen are now implemented for the next test build. This supersedes the earlier automatic-saving-pending notes. Publishing the updated rules and actual phone acceptance remain pending. Live purchase restoration is not connected. See [Automatic cloud saving](AUTOMATIC_CLOUD_SAVE.md).


## December 7, 2026 phone acceptance and deletion requests

The user installed the correct automatic-cloud-save APK, observed Saved to your account, then confirmed that completing a new board advanced the save automatically without Save Now. This supersedes the pending phone auto-save acceptance note. Fresh-device recovery remains deferred at the user's request because no spare phone is available.

The user selected manual deletion requests on the free Spark plan, with info@lunyxinteractivestudios.com and www.lunyxinteractivestudios.com as the support details. The request flow, operator checklist, page and test APK are prepared; the updated deletion rules and public request page have not been published by the agent. Firebase CLI publication needs an authorized login. See [Account deletion operations](ACCOUNT_DELETION_OPERATIONS.md). No main-account deletion or billing change was performed.


## December 8, 2026 deletion page publication

The owner authorized Firebase CLI sign-in and publication. The deletion-request page is live at https://unscrew-wonders-deletion.web.app/account-deletion/ on a new dedicated Hosting site. HTTPS verification returned 200 and matched the prepared HTML and support email. Hosting only was deployed; the default site, studio website, Firebase rules and billing plan were not changed. The owner also confirmed the in-app Keep My Account cancellation preserved progress and cloud saving resumed successfully. Use the live URL in Play Console; native destructive acceptance still needs a dedicated test account. Receipt: Logs/AccountDeletionWebsitePublication.json.

