using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopAccountDeletionFlowTests
    {
        private sealed class Journal:IWorkshopDeletionJournal
        {
            public WorkshopDeletionIntent value;public bool failRead,failWrite,failClear;
            public WorkshopDeletionIntent Read(){if(failRead)throw new IOException();return value==null?null:JsonUtility.FromJson<WorkshopDeletionIntent>(JsonUtility.ToJson(value));}
            public void Write(WorkshopDeletionIntent intent){if(failWrite)throw new IOException();value=JsonUtility.FromJson<WorkshopDeletionIntent>(JsonUtility.ToJson(intent));}
            public void Clear(){if(failClear)throw new IOException();value=null;}
        }
        private sealed class Store:IWorkshopDeletionRequestStore
        {
            public int calls,creates;public bool exists;public Func<string,Task<WorkshopDeletionReceipt>> submit;
            public Task<WorkshopDeletionReceipt> SubmitAndVerifyAsync(string uid){calls++;if(!exists){creates++;exists=true;}return submit!=null?submit(uid):Task.FromResult(new WorkshopDeletionReceipt(uid,DateTime.UtcNow));}
        }
        private Journal journal;private Store store;private WorkshopAccountDeletion flow;
        private string uid,owner;private bool busy,failCleanup,failSignOut;private int auths,cleans,signouts;
        private Func<Task> authenticate;
        private WorkshopAccountDeletion Make()=>new WorkshopAccountDeletion(store,journal,()=>uid,()=>owner,()=>busy,async user=>{auths++;Assert.That(user,Is.EqualTo("alice"));if(authenticate!=null)await authenticate();},user=>{Assert.That(journal.value.phase,Is.EqualTo(2));Assert.That(user,Is.EqualTo("alice"));if(failCleanup)throw new IOException();cleans++;},user=>{signouts++;if(failSignOut)throw new IOException();uid=null;return Task.CompletedTask;});
        [SetUp]public void Prepare(){journal=new Journal();store=new Store();uid=owner="alice";busy=failCleanup=failSignOut=false;auths=cleans=signouts=0;authenticate=null;flow=Make();}
        [Test]public void ReviewPausesSavingButDoesNotRequestOrEraseAnything()
        {flow.Review();Assert.That(flow.HoldsSaving,Is.True);Assert.That(flow.BlocksGameplay,Is.False);Assert.That(flow.Message,Does.Contain("Google account is not deleted"));Assert.That(store.calls+cleans+signouts,Is.Zero);}
        [Test]public void CancelReviewPreservesAccountDataAndResumesSaving()
        {flow.Review();flow.Cancel();Assert.That(flow.HoldsSaving,Is.False);Assert.That(store.calls+cleans+signouts,Is.Zero);Assert.That(uid,Is.EqualTo("alice"));}
        [TestCase("")][TestCase("delete")][TestCase("DELETE ")]
        public async Task ExactExplicitConfirmationIsRequired(string typed)
        {flow.Review();await flow.ConfirmAsync(typed);Assert.That(store.calls+cleans+signouts+auths,Is.Zero);}
        [Test]public async Task GuestCannotRequestAnyAccountDeletion()
        {uid=null;flow.Review();await flow.ConfirmAsync("DELETE");Assert.That(store.calls+cleans+auths,Is.Zero);Assert.That(flow.Reviewing,Is.False);}
        [Test]public async Task DifferentLocalOwnerCannotBeErased()
        {owner="bob";flow.Review();await flow.ConfirmAsync("DELETE");Assert.That(store.calls+cleans+auths,Is.Zero);}
        [Test]public async Task ActiveCloudOperationMustFinishBeforeIdentityAndDeletion()
        {busy=true;flow.Review();await flow.ConfirmAsync("DELETE");Assert.That(auths+store.calls+cleans,Is.Zero);busy=false;await flow.ConfirmAsync("DELETE");Assert.That(flow.Submitted,Is.True);}
        [Test]public async Task VerifiedManualRequestErasesLocalCopyAndSignsOutWithoutClaimingAccountAlreadyDeleted()
        {flow.Review();await flow.ConfirmAsync("DELETE");Assert.That(auths,Is.EqualTo(1));Assert.That(store.calls,Is.EqualTo(1));Assert.That(cleans,Is.EqualTo(1));Assert.That(signouts,Is.EqualTo(1));Assert.That(flow.Submitted,Is.True);Assert.That(flow.HoldsSaving,Is.False);Assert.That(journal.value,Is.Null);Assert.That(flow.Message,Does.Contain("within 7 days"));Assert.That(flow.Message,Does.Not.Contain("Account deleted successfully"));}
        [Test]public async Task CancellationOfGoogleConfirmationDoesNotSendOrErase()
        {authenticate=()=>Task.FromException(new OperationCanceledException());flow.Review();await flow.ConfirmAsync("DELETE");Assert.That(store.calls+cleans+signouts,Is.Zero);Assert.That(flow.BlocksGameplay,Is.False);Assert.That(journal.value,Is.Null);}
        [Test]public async Task FailedLocalIntentWritePreventsAnyRemoteRequest()
        {journal.failWrite=true;flow.Review();await flow.ConfirmAsync("DELETE");Assert.That(store.calls+cleans+auths,Is.Zero);Assert.That(flow.BlocksGameplay,Is.True);}
        [Test]public async Task AccountChangeDuringReauthenticationPreventsRequestAndCleanup()
        {authenticate=()=>{uid="bob";return Task.CompletedTask;};flow.Review();await flow.ConfirmAsync("DELETE");Assert.That(store.calls+cleans,Is.Zero);Assert.That(uid,Is.EqualTo("bob"));}
        [Test]public async Task OfflineRequestRetainsLocalDataAndBlocksUploadingAgain()
        {store.submit=_=>Task.FromException<WorkshopDeletionReceipt>(new IOException());flow.Review();await flow.ConfirmAsync("DELETE");Assert.That(cleans+signouts,Is.Zero);Assert.That(flow.BlocksGameplay,Is.True);Assert.That(flow.HoldsSaving,Is.True);Assert.That(flow.Submitted,Is.False);flow.Cancel();Assert.That(flow.HoldsSaving,Is.True);}
        [Test]public async Task AmbiguousRequestAfterRestartRetriesIdempotently()
        {store.submit=_=>Task.FromException<WorkshopDeletionReceipt>(new IOException());flow.Review();await flow.ConfirmAsync("DELETE");store.submit=null;flow=Make();await flow.RetryAsync();Assert.That(store.creates,Is.EqualTo(1));Assert.That(store.calls,Is.EqualTo(2));Assert.That(cleans,Is.EqualTo(1));Assert.That(flow.Submitted,Is.True);}
        [Test]public async Task MissingOrOtherUsersProofCannotEraseLocalData()
        {foreach(bool missing in new[]{true,false}){Prepare();store.submit=_=>Task.FromResult(missing?null:new WorkshopDeletionReceipt("bob",DateTime.UtcNow));flow.Review();await flow.ConfirmAsync("DELETE");Assert.That(cleans+signouts,Is.Zero);Assert.That(flow.BlocksGameplay,Is.True);}}
        [Test]public async Task AccountChangeWhileRequestIsInFlightNeverErasesAnotherUsersProgress()
        {var pending=new TaskCompletionSource<WorkshopDeletionReceipt>();store.submit=_=>pending.Task;flow.Review();var op=flow.ConfirmAsync("DELETE");uid="bob";pending.SetResult(new WorkshopDeletionReceipt("alice",DateTime.UtcNow));await op;Assert.That(cleans+signouts,Is.Zero);Assert.That(flow.BlocksGameplay,Is.True);}
        [Test]public async Task DuplicateTapsSubmitOnlyOneRequest()
        {var pending=new TaskCompletionSource<WorkshopDeletionReceipt>();store.submit=_=>pending.Task;flow.Review();var op=flow.ConfirmAsync("DELETE");await flow.ConfirmAsync("DELETE");await flow.RetryAsync();Assert.That(store.calls,Is.EqualTo(1));pending.SetResult(new WorkshopDeletionReceipt("alice",DateTime.UtcNow));await op;Assert.That(cleans,Is.EqualTo(1));}
        [Test]public async Task CleanupFailureKeepsAcceptedIntentForSafeRetry()
        {failCleanup=true;flow.Review();await flow.ConfirmAsync("DELETE");Assert.That(journal.value.phase,Is.EqualTo(2));Assert.That(signouts,Is.Zero);failCleanup=false;flow=Make();await flow.RetryAsync();Assert.That(store.calls,Is.EqualTo(1));Assert.That(flow.Submitted,Is.True);}
        [Test]public async Task AcceptedRequestCanFinishAfterRestartWithoutAnotherSignIn()
        {failSignOut=true;flow.Review();await flow.ConfirmAsync("DELETE");Assert.That(journal.value.phase,Is.EqualTo(2));uid=null;failSignOut=false;flow=Make();await flow.RetryAsync();Assert.That(auths,Is.EqualTo(1));Assert.That(store.calls,Is.EqualTo(1));Assert.That(flow.Submitted,Is.True);}
        [Test]public void CorruptIntentFailsClosedInsteadOfResumingAutosave()
        {journal.failRead=true;flow=Make();Assert.That(flow.HoldsSaving,Is.True);Assert.That(flow.BlocksGameplay,Is.True);Assert.That(flow.Message,Does.Contain("support"));}
        [Test]public async Task FailureToClearAfterCancelledIdentityKeepsSavingPaused()
        {journal.failClear=true;authenticate=()=>Task.FromException(new OperationCanceledException());flow.Review();await flow.ConfirmAsync("DELETE");Assert.That(flow.BlocksGameplay,Is.True);Assert.That(store.calls+cleans,Is.Zero);}
        [Test]public async Task FailedIdentityBeforeSendingCanBeCancelledSafely()
        {authenticate=()=>Task.FromException(new IOException());flow.Review();await flow.ConfirmAsync("DELETE");Assert.That(flow.CanCancel,Is.True);flow.Cancel();Assert.That(flow.HoldsSaving,Is.False);Assert.That(store.calls+cleans,Is.Zero);Assert.That(journal.value,Is.Null);}
    }
    public sealed class WorkshopAccountDeletionLocalTests
    {
        private string root;
        [SetUp]public void Prepare()
        {root=Path.Combine(Path.GetTempPath(),"UnscrewDelete-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);WorkshopDeletionLocalData.TestRoot=root;WorkshopDeletionJournal.TestRoot=root;PlayerPrefs.DeleteKey(WorkshopCloudBackupSafety.OwnerKey);PlayerPrefs.DeleteKey(WorkshopCloudBackupSafety.PendingOwnerKey);PlayerPrefs.DeleteKey(WorkshopDeletionJournal.Key);}
        [TearDown]public void Clean()
        {
            foreach(var key in WorkshopLocalSaveBackup.KnownKeys().Keys)PlayerPrefs.DeleteKey(key);
            foreach(string key in new[]{WorkshopCloudBackupSafety.OwnerKey,WorkshopCloudBackupSafety.PendingOwnerKey,WorkshopDeletionJournal.Key,WorkshopAccountSession.SyncKey("alice"),"Deletion.Unrelated.Test"})PlayerPrefs.DeleteKey(key);
            // Verified fixture root only; never recurse over a computed workspace path.
            var expected=Path.Combine(Path.GetTempPath(),Path.GetFileName(root));if(Path.GetFullPath(root)!=Path.GetFullPath(expected) || !Path.GetFileName(root).StartsWith("UnscrewDelete-"))throw new IOException();
            Directory.Delete(root,true);WorkshopDeletionLocalData.TestRoot=null;WorkshopDeletionJournal.TestRoot=null;PlayerPrefs.Save();
        }
        [Test]public void CleanupRemovesAppPreferencesAndOnlyOwnedSafetyDirectories()
        {
            foreach(string dir in new[]{"AccountSafetyBackup","CloudBackupSafety","CloudRestore"}){Directory.CreateDirectory(Path.Combine(root,dir));File.WriteAllText(Path.Combine(root,dir,"save.json"),"private game save");}
            Directory.CreateDirectory(Path.Combine(root,"Unrelated"));File.WriteAllText(Path.Combine(root,"Unrelated","keep.txt"),"keep");
            PlayerPrefs.SetString(WorkshopEconomy.Key,RestoreFixture.Wallet());PlayerPrefs.SetString(WorkshopPlayerProfile.NameKey,"Player");WorkshopCloudBackupSafety.Bind("alice");
            PlayerPrefs.SetString(WorkshopAccountSession.SyncKey("alice"),"ack");PlayerPrefs.SetString("Deletion.Unrelated.Test","keep");new WorkshopDeletionJournal().Write(new WorkshopDeletionIntent {userId="alice",phase=2});
            WorkshopDeletionLocalData.Clear("alice");
            Assert.That(WorkshopLocalSaveBackup.Capture().entries,Is.Empty);Assert.That(WorkshopCloudBackupSafety.Owner,Is.Empty);Assert.That(PlayerPrefs.HasKey(WorkshopAccountSession.SyncKey("alice")),Is.False);
            Assert.That(new WorkshopDeletionJournal().Read().phase,Is.EqualTo(2));Assert.That(File.Exists(Path.Combine(root,"Unrelated","keep.txt")),Is.True);Assert.That(PlayerPrefs.HasKey("Deletion.Unrelated.Test"),Is.False);
            Assert.That(Directory.Exists(Path.Combine(root,"CloudBackupSafety")),Is.False);
        }
        [Test]public void CleanupCannotEraseAnotherLocalOwnersData()
        {PlayerPrefs.SetString(WorkshopEconomy.Key,RestoreFixture.Wallet(777));WorkshopCloudBackupSafety.Bind("bob");Assert.Throws<IOException>(()=>WorkshopDeletionLocalData.Clear("alice"));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(777));}
        [Test]public void JournalPersistsAndNeverEntersCloudGameplaySnapshots()
        {var journal=new WorkshopDeletionJournal();journal.Write(new WorkshopDeletionIntent {userId="alice",phase=1});Assert.That(new WorkshopDeletionJournal().Read().userId,Is.EqualTo("alice"));Assert.That(WorkshopLocalSaveBackup.Capture().entries.Any(e=>e.key==WorkshopDeletionJournal.Key),Is.False);journal.Clear();Assert.That(journal.Read(),Is.Null);}
        [Test]public void CorruptedSerializedJournalIsRejected()
        {PlayerPrefs.SetString(WorkshopDeletionJournal.Key,"null");Assert.Throws<IOException>(()=>new WorkshopDeletionJournal().Read());}
        [Test]public void AcceptedReceiptSurvivesPreferenceWipeAndLegacyDynamicRunDataIsRemoved()
        {
            new WorkshopDeletionJournal().Write(new WorkshopDeletionIntent {userId="alice",phase=2});PlayerPrefs.SetString("ScrewPuzzle.Run.BeforeEightHoles.old-board:old-attempt","old run");
            WorkshopDeletionLocalData.Clear("alice");Assert.That(PlayerPrefs.HasKey("ScrewPuzzle.Run.BeforeEightHoles.old-board:old-attempt"),Is.False);Assert.That(PlayerPrefs.HasKey(WorkshopDeletionJournal.Key),Is.False);
            Assert.That(new WorkshopDeletionJournal().Read().userId,Is.EqualTo("alice"));new WorkshopDeletionJournal().Clear();Assert.That(new WorkshopDeletionJournal().Read(),Is.Null);
        }
        [Test]public void LocalCleanupRequiresAVerifiedReceipt()
        {PlayerPrefs.SetString(WorkshopEconomy.Key,RestoreFixture.Wallet(777));Assert.Throws<IOException>(()=>WorkshopDeletionLocalData.Clear("alice"));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(777));}
    }
}
