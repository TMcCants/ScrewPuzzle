# Manual account-deletion requests (Spark plan)

The owner chose manual fulfillment on Firebase's free Spark plan. Support: **info@lunyxinteractivestudios.com**. Studio website: **https://www.lunyxinteractivestudios.com/**. No billing plan has been changed, no live user deletion has been performed and no actual support emails have been sent by development tools.

## Player experience

Settings > Cloud Save > Request account deletion shows the data scope and a seven-day processing target. The player types DELETE and confirms their Google identity. A recent-authenticated, owner-only transaction creates `accountDeletionRequests/{uid}` with schemaVersion=1, status=pending and a server requestedAt timestamp. An existing request is preserved. A server read is required before claiming submission or erasing local progress.

Once verified, the app clears all Unity preferences for this app—including historical/dynamic run backups, progression, settings and sync metadata—and the app's AccountSafetyBackup/CloudBackupSafety/CloudRestore directories, then signs out. It first verifies local ownership, so another locally owned profile cannot be erased. A minimal accepted-request receipt outside PlayerPrefs survives the wipe and is removed only after sign-out finishes; this lets interrupted cleanup resume safely. Files outside the three owned safety directories and the request receipt remain untouched. It says **Deletion requested**, not account deleted. The cloud saves and Firebase Authentication account are deleted by the operator below. The Google account itself is never deleted. A seven-day completion target is a manual service commitment; monitor the queue and support mailbox daily.

Opening review pauses new save attempts. Confirmed pending intents survive restarts. Requests with ambiguous outcomes keep saving/gameplay paused and can be retried idempotently. Cancelling before any remote attempt resumes saving without erasing progress. Local cleanup is repeatable and cannot erase another local owner's profile or traverse linked safety directories. A failure after a verified request resumes cleanup/sign-out without submitting another request. If a request was fulfilled before a previously ambiguous client could verify it, support may need to help that user clear the already-requested local copy; do not claim completion or bypass the ownership checks automatically.

## Fulfill in-app requests

1. In the **Unscrew Wonders** Firebase project, inspect Firestore > accountDeletionRequests. The document ID is the exact Firebase UID. In-app requests were authenticated and recently reauthenticated; do not mistake a display name for the UID.
2. Find that UID in Authentication > Users and verify that the UID and account details correspond. Record the support case privately; never request passwords or Google verification codes.
3. Keep the request document present. Its presence prevents both initial and latest saves from being created or updated by old devices, including transactions that were already in flight.
4. Delete both `players/{uid}/backups/initial` and `players/{uid}/backups/latest`, plus any other documents/subcollections associated with that UID if additional features have been added. Inspect subcollections explicitly; deleting a parent document by itself is not a reliable substitute for deleting descendants.
5. Delete that exact UID from **Firebase Authentication > Users**. This removes the game's Firebase sign-in record, not the person's Google account. Never delete a Firebase developer/project administrator account as part of this workflow.
6. Verify all associated cloud documents and the Auth UID are gone. Only then change the request's status to `completed` and add a `completedAt` Timestamp. Preserve its original requestedAt value.
7. Keep that minimal request record until seven days after completion to stop stale clients recreating saves, then delete it manually. This security record contains no saved game, email or OAuth token. Delete related support emails within 30 days after completion. These disclosed retention periods require operator follow-through; Spark does not schedule this cleanup for you.

## Fulfill web/email requests

The web page opens an email draft; the user must press Send in their email app. It does not pretend to submit a background request. Email requests are not automatically recorded in Firestore.

Before acting, look up the game account using the supplied sign-in email. Send a verification reply to the email **recorded on the Firebase Auth account**, not an alternate reply address supplied by the requester. Include a unique, unpredictable case phrase and require the owner to reply confirming deletion with that phrase. This is a studio support check, not a Google verification code. Do not accept a bare spoofable From address, display name or claimed UID as proof of ownership.

After verification, create `accountDeletionRequests/{uid}` as an administrator with schemaVersion=1, status=pending and a requestedAt Timestamp. Then follow the same cloud-data/Auth removal and retention steps above. Tell the requester when processing finishes. Never silently delete another user's account based on an unverified email.

## Publication

The proposed public page is `Firebase/hosting/public/account-deletion/index.html`. It identifies the app/studio, explains scope/timing/retention, provides a no-app-required email path, and includes a draft-email form. It can be adapted to the existing studio website, or published to a dedicated free Firebase Hosting site using the prepared `Firebase/Publish-DeletionPage.ps1` helper. That helper creates a new dedicated site so it does not overwrite any current website; it deploys Hosting only, not rules or Functions, and verifies the resulting page.

Published December 8, 2026 after the owner authorized Firebase CLI sign-in: **https://unscrew-wonders-deletion.web.app/account-deletion/**. The dedicated site is `unscrew-wonders-deletion` inside the existing `unscrew-wonders` project; the default Firebase site and studio website were not overwritten. Deployment targeted Hosting only. HTTPS verification returned 200, matched the complete prepared HTML, confirmed the support address and verified the security headers. Receipt: `Logs/AccountDeletionWebsitePublication.json`. Use this verified URL in Play Console's account-deletion field and link it from the studio website. No Blaze upgrade was made. The publisher now checks existing authorization before requesting another login.

Publish the complete updated `Firebase/firestore.rules` before installing the new APK. Otherwise its request/deletion-status reads will be denied. The in-app interface is Android/Google-specific for this test milestone; the Apple native reauthentication adapter still needs implementation before the Apple release.

Do **not** test confirmed deletion on the main game account. Review/cancel is safe; submission intentionally erases local progress after online confirmation. Use isolated automated tests or a dedicated test account/profile for a real destructive acceptance test. The owner confirmed automatic gameplay saving on the phone; fresh-device restoration remains deferred because no spare phone is available.

## Validation

The broad Unity run exercised 153 cases; its only failure was an inconsistent exception type for a malformed local journal. Journal reads now normalize that corruption to an I/O error while keeping saving blocked. Focused reruns cover confirmation/cancellation, owner/account changes, recent-identity failures, ambiguous submissions, idempotent retries, interrupted cleanup/sign-out, all-preference cleanup and the accepted receipt surviving that wipe. The cleanup test was renamed to reflect its stronger all-app-preference scope; filesystem boundary protection remains checked. Latest results are aggregated by current case name in `Logs/AccountDeletionValidation.json`.

Local Firestore tests include 23 deletion-specific cases plus 44 existing save/backup compatibility cases. They verify owner/recent-auth requirements, immutable minimal requests, privacy between accounts and blocking both new writes and in-flight transactions after a deletion request. Six web tests cover email recipient/header safety, validation, honest draft-only messaging and a no-JavaScript email route. The web page was also previewed locally at phone width.

Final validation: **157 unique Unity checks, 67 Firestore-rule checks and 6 web checks passed**. The signed Android APK builds successfully with zero errors and 13 existing SDK/icon/platform warnings. It retains the previous app signer and native Google identity bridge. The preservation audit confirms all 813 baseline files outside the eight intended existing-file edits remain unchanged, including board content and artwork; eleven integration runtime files plus both account configuration files match the isolated tester and builder. Editor-only filesystem hooks are absent from the APK.

All development requests use demo Firebase emulator projects or fake stores. No main-account request, cloud deletion or support email was sent. New native Google reauthentication/deletion-request acceptance still needs a dedicated disposable test account; do not use the main profile. The web page and updated live rules have not been published by development tools.

Receipts: `Logs/AccountDeletionValidation.json`, `AccountDeletionPreservation.json`, `AccountDeletionTests.xml`, `AccountDeletionCleanupTests.xml`, `AccountDeletionRulesTests.json`, `AccountDeletionSaveRulesTests.json`, `AccountDeletionInitialRulesTests.json`, `AccountDeletionWebTests.json`, `AccountDeletionAndroidBuild.json`, `AccountDeletionApkVerification.json`. Page preview: `Logs/AccountDeletion-Web-540.png`.

References: [Google Play deletion-request requirements](https://support.google.com/googleplay/android-developer/answer/13327111), [Firebase Unity reauthentication](https://firebase.google.com/docs/auth/unity/manage-users).
