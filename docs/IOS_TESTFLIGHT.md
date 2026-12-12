# iOS TestFlight preparation

Reviewed December 11, 2026. Owner confirms active Apple Developer membership and no Mac access. Goal: distribute the latest game to Apple testers through TestFlight. No Apple upload or cloud build has been performed.

## Setup completed in the connected accounts

- Unity Cloud project: ScrewPuzzle (`08249624-9d47-44e5-a89d-0bbfab603f88`), organization `2476039705937`.
- GitHub source connection saved successfully for `TMcCants/ScrewPuzzle` using the owner's token authorization. The repository is public. No source changes have been pushed during this setup.
- Apple explicit App ID registered: `com.lunyxinteractivestudios.screwpuzzle`, team `GUMSL3S2LP`.
- App Store Connect app created and verified: [Unscrew Wonders](https://appstoreconnect.apple.com/apps/6846231729/distribution), app ID `6846231729`, SKU `unscrew-wonders-ios`, English (U.S.). The initial public-store draft is version 1.0; no build or submission exists.
- An unsaved iOS target form is prepared with Unity 6000.3.23f1, macOS Tahoe, Xcode 26.5.0, Apple Silicon and Mac Standard. Auto-build and scheduled builds remain off. Signing credentials are required to finish setup. The selected remote main branch is an old source snapshot and must be replaced or updated before building the current game.
- No Apple distribution certificates existed at inspection. A local encrypted signing key and verified CSR have been prepared outside the repository under the user's Codex credentials directory. Issuing the certificate and storing signing credentials in Unity remain pending.
- Unity's SSH key regeneration returned RSA despite the selected Ed25519 type, and GitHub rejected the original generated key as too short. No deploy key was installed. The saved token connection replaces that unsuccessful route.
- Owner uploaded the prepared CSR and issued Apple Distribution certificate `PJXAGULSB7`, expiring December 11, 2027. App Store profile `AG6BHYC9N6`, named `Unscrew Wonders - App Store`, is active for the registered bundle ID and certificate, with the same expiry. Download attempts through the controlled browser failed (certificate download timed out; profile download returned `ERR_BLOCKED_BY_CLIENT`). Local certificate/profile packaging and upload to Unity remain pending.
- Owner subsequently downloaded the certificate and profile into the local credentials directory. Verified: certificate matches the encrypted local private key and team; provisioning CMS signature is intact; embedded certificate and exact app identifier match; `beta-reports-active` is true and `get-task-allow` is false. Created `UnscrewWonders-AppleDistribution.p12` outside the repository and verified password-protected import with private key and matching certificate thumbprint. Its password is retained in a Windows-user-encrypted DPAPI file. Uploading this signing identity to Unity is the next pending step; no build has started.
- Owner approved uploading the package, password and provisioning profile to Unity, enabled extension file uploads, and entered the package password. Target **Unscrew Wonders - iOS TestFlight** (`unscrew-wonders-ios-testflight`) is now saved. Reopened the saved target and verified `Lunyx Apple Distribution` credentials, App Store profile type, exact bundle ID, certificate identity/expiry, pinned Unity/Xcode/Mac Standard settings, and disabled auto-build/scheduling. Temporary plaintext password-transfer file was removed; encrypted local backup remains. No build has started. Target currently references the old `main` branch and must be updated to the reviewed current source before use.

## First iPhone beta scope

Approved by the owner: gameplay and local saves first. iOS builds omit the Home Store button and Google account button, replace Cloud Save settings with Saved Game information, and refuse direct entry to purchase/account/cloud recovery pages. Local nickname, icons, frames, progression, wallet and puzzle resume remain available. Settings explains that saves stay on the device and deleting the app can remove progress. Android retains its existing features. Existing test-ad configuration is retained; live ads remain disabled.

Implementation is isolated on `codex/ios-testflight`, with the current game source copied from the working Android project. `WorkshopIosBuild` configures the Apple bundle/team, IL2CPP, device SDK, iOS 15 minimum, build number 1 and the existing opaque 1024px icon before iOS builds. Version remains 0.9.8. No store purchases are available in this beta.

Validation: seven distinct selected checks pass with the iOS compilation target: beta UI and local profile, three tutorial scenarios, corrupted-save recovery, deeper Robot resume/completion, and move/tray-unlock persistence across navigation and play-session restart. Legacy resume assertions were corrected to count retained screws across trays and rack and to verify the new empty attempt created immediately after a restart. No save implementation changes were needed. Evidence is in `Logs/IosBetaValidation.json`, the referenced test XML files, and `Logs/IosBetaSourceAudit.json`. The audit matches 1,958 unchanged project files to the current Android source, with no unexpected differences. These Editor checks do not establish native iPhone performance or signed IPA validity; the Mac cloud build and physical-device checks remain required.

### Proposed TestFlight What to Test

Please test installation and first launch, the guided Radio tutorial, dragging and tapping screws on every side, tray matching, win/loss and restart, board/collection progression, sound/music controls, and screen layout around the notch/home indicator. Leave a board halfway through, close and reopen the app, and verify the saved attempt continues. Check nickname/icon/frame changes after reopening. Report the iPhone model, iOS version, board name and steps for any problem.

This beta saves progress on this device only. Sign-in, cloud transfers and purchases are unavailable. Deleting the app can remove progress. Ads, when available, are test ads.

## Build route

Cloud build 1 exported the Unity player successfully, then failed at Xcode archive because Firebase/GoogleUtilities/leveldb Swift package resource bundles had no development team. Unity Build Automation clears the project team during signing. Set the target's Custom Fastlane Configuration Path to `tools/ios/fastlane.json`; its Gymfile supplies the existing Apple team to xcodebuild, preserving manual distribution signing and the modern build system. This does not change Android settings or disable app signing. Native rebuild remains required to validate this fix.

Use Unity Build Automation with a macOS builder. Unity 6000.3.23f1 is available and selected. The existing public GitHub repository is connected; the working Android project contains extensive modified and untracked game content, so a build from its old remote main branch cannot be assumed to match Android release 14. The iOS branch captures the current source for review and cloud builds.

Configure Apple distribution signing in the cloud provider's credential storage. Register the bundle ID and create the matching App Store Connect app record before upload. Keep private signing material in credential storage rather than source control. Confirm provider pricing in the dashboard before enabling paid usage.

## Observed project state

- Unity 6000.3.23f1; game version 0.9.8; latest documented Android release is code 14.
- Local Unity installation includes iOSSupport.
- ProjectSettings has an Android application identifier, but no explicit iPhone identifier; iPhone build number is 0 and Apple developer team is blank.
- WorkshopBilling connects and validates purchases only in Android player builds. iOS purchases require a StoreKit adapter and validation/restore support, or an explicitly scoped gameplay beta with unavailable purchasing clearly handled.
- WorkshopAccountSession supports account sign-in only on Android. iOS needs a deliberate account/guest experience; Android cloud-save behavior cannot be promised on iPhone.
- Android Firebase configuration is present; no app-specific GoogleService-Info.plist was found. Native iOS Firebase libraries are present, which does not establish working iOS service configuration.
- AdMob has the Google sample iOS app ID and platform-specific sample ad units. Test ads are enabled and live ads disabled. Device behavior still needs verification.

## Release sequence

1. Inspect the owner's Unity Cloud project and App Store Connect app records; establish the bundle ID, team, source repository and cloud build access.
2. Decide the first beta's feature scope for purchases and account/cloud saves. Implement and verify that scope without changing the Android release configuration.
3. Configure iOS identity, icons, signing, increasing build number and required native service settings; check privacy manifests and export compliance against the actual build.
4. Build and sign on the cloud macOS runner, resolve native dependency/build errors, then upload to App Store Connect.
5. Process the build, complete TestFlight metadata and review information, and submit the first external-test build for beta review.
6. After approval, enable the tester group or invitation link. Verify installation, new-player tutorial, board progression, suspend/resume, saves, audio, safe areas, and every enabled ad/account/purchase feature on physical Apple devices.

## References

- [Unity: iOS cloud build configuration](https://docs.unity.com/en-us/build-automation/basic-build-configuration/set-up-an-ios-build-configuration)
- [Unity: signing an iOS application](https://docs.unity.com/en-us/build-automation/sign-build-artifacts/sign-an-ios-application)
- [Apple: TestFlight](https://developer.apple.com/testflight/)
- [Apple: upload builds](https://developer.apple.com/help/app-store-connect/manage-builds/upload-builds/)

Apple API access is approved. Developer key 45C8G63R5U is stored outside the repository and authenticated successfully against the Unscrew Wonders app record. tools/ios/AppStoreConnect.ps1 supports local Windows authentication, build upload and status checks, so the API private key need not be shared with Unity. Cloud build 2 is pinned to 50cfe0d59d999011b06d6ff3c04e903ffaa89bdc with the custom Fastlane configuration saved.

Cloud build 2 succeeded: Xcode archive and App Store IPA export completed with the Fastlane signing fix. Unity published the 162,336,677-byte IPA. Apple API authentication is verified. TestFlight review contact details are saved and Lunyx Internal group exists with automatic distribution off. Edge still requires the owner to finalize the IPA download; no build has been uploaded to Apple yet.

Apple accepted the complete IPA upload for 0.9.8 (1), upload ID d513ed74-02e2-4934-b435-56662f0a01ec. Delivery state COMPLETE; build processing remains in progress with no errors. Warning 90725 concerns the future April 2027 iOS 27 SDK requirement. IPA identity, distribution entitlements, checksum and processing evidence are recorded in Logs/IosIpaIdentity.json, Logs/IosIpaAudit.json and Logs/IosAppleUpload.json. This is not yet approval for external testers.

Apple processing completed successfully: build 0.9.8 (1) is VALID and visible in TestFlight. Export compliance is pending owner confirmation of the standard encryption declaration and France distribution. No external review submission or tester distribution has occurred yet.

Owner approved standard encryption and no France distribution for this beta. Declaration saved. External group iPhone Beta - No France (464663a9-6224-4100-bffe-791de6ea8cf8) contains build 0.9.8 (1), submitted for Beta App Review and visibly Waiting for Review. Review contact and What to Test are complete; sign-in not required. Group has 0 testers; no public link or invitations have been enabled, keeping France exclusion enforceable through selected invitations. Next step after Apple approval: add intended testers outside France. API submission evidence is in Logs/IosBetaReviewSubmission.json.
