using System;
using System.IO;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopAutomaticCloudSaveTests
    {
        private sealed class Store:IWorkshopAutomaticSaveStore
        {
            public WorkshopCloudRestoreProof remote;public int reads,writes;
            public Func<Task<WorkshopCloudRestoreProof>> read;
            public Func<string,string,string,long,Task<WorkshopCloudRestoreProof>> write;
            public Task<WorkshopCloudRestoreProof> ReadAsync(string uid){reads++;return read!=null?read():Task.FromResult(remote);}
            public Task<WorkshopCloudRestoreProof> WriteAsync(string uid,string payload,string digest,long revision)
            {
                writes++;if(write!=null)return write(uid,payload,digest,revision);
                if((remote!=null && remote.IsLatest?remote.Revision:0)!=revision)throw new WorkshopCloudConflictException();
                remote=new WorkshopCloudRestoreProof(uid,payload,digest,DateTime.UtcNow,revision+1,true);return Task.FromResult(remote);
            }
        }
        private Store store;private string uid,owner,reserved,payload,restored;private bool fresh,persistFails;
        private WorkshopCloudSyncState state;private WorkshopAutomaticCloudSave flow;
        private static WorkshopCloudSyncState Copy(WorkshopCloudSyncState state)=>state==null?null:JsonUtility.FromJson<WorkshopCloudSyncState>(JsonUtility.ToJson(state));
        private WorkshopAutomaticCloudSave Make()=>new WorkshopAutomaticCloudSave(store,()=>uid,()=>string.IsNullOrEmpty(owner)?reserved:owner,()=>payload,()=>fresh,_=>Copy(state),(user,value)=>{if(persistFails)throw new IOException();if(value.pendingRevision>=0 && string.IsNullOrEmpty(owner))reserved=user;state=Copy(value);},value=>{owner=value;reserved="";},()=>restored);
        private void Change(int coins){var save=RestoreFixture.Save();save.entries[0].text=RestoreFixture.Wallet(coins);payload=JsonUtility.ToJson(save);}
        private static WorkshopCloudRestoreProof Remote(string payload,long revision=1,string user="alice",bool latest=true)=>new WorkshopCloudRestoreProof(user,payload,WorkshopInitialCloudBackup.Digest(payload),DateTime.UtcNow,revision,latest);
        [SetUp]public void Prepare(){store=new Store();uid="alice";owner=reserved="";payload=RestoreFixture.Payload();restored="";fresh=false;persistFails=false;state=null;flow=Make();}
        [Test]public async Task FirstSignedInProfileSavesAndBindsOnlyAfterVerification()
        {await flow.TickAsync();Assert.That(store.writes,Is.EqualTo(1));Assert.That(state.revision,Is.EqualTo(1));Assert.That(owner,Is.EqualTo("alice"));Assert.That(flow.Message,Does.Contain("Saved to your account"));Assert.That(payload,Is.EqualTo(store.remote.Payload));}
        [Test]public async Task UnchangedStateDoesNotProduceRepeatedWritesOrRapidReads()
        {await flow.TickAsync();await flow.TickAsync();await flow.TickAsync(true);Assert.That(store.writes,Is.EqualTo(1));Assert.That(store.reads,Is.EqualTo(2));}
        [Test]public async Task LocalProgressAdvancesByOneRevisionWithNoMerging()
        {await flow.TickAsync();Change(90);await flow.TickAsync();Assert.That(state.revision,Is.EqualTo(2));Assert.That(WorkshopRestoreSnapshot.Parse(store.remote.Payload).Coins,Is.EqualTo(90));}
        [Test]public async Task GuestNeverReadsWritesOrBinds()
        {uid=null;await flow.TickAsync(true);Assert.That(store.reads+store.writes,Is.Zero);Assert.That(owner,Is.Empty);}
        [Test]public async Task OtherOwnerCannotUploadTheirLocalWalletToThisAccount()
        {owner="bob";await flow.TickAsync(true);Assert.That(store.reads+store.writes,Is.Zero);Assert.That(flow.HasConflict,Is.True);}
        [Test]public async Task FreshPhoneOffersContinueWithoutUploadingDefaults()
        {fresh=true;Change(0);store.remote=Remote(RestoreFixture.Payload(),7);await flow.TickAsync();Assert.That(flow.ContinueAvailable,Is.True);Assert.That(flow.TakeContinueOffer(),Is.True);Assert.That(flow.TakeContinueOffer(),Is.False);Assert.That(store.writes,Is.Zero);Assert.That(state,Is.Null);Assert.That(owner,Is.Empty);}
        [Test]public async Task ExistingUnboundPlayedProfileCannotOverwriteAnExistingCloudSave()
        {Change(999);store.remote=Remote(RestoreFixture.Payload(),7);await flow.TickAsync();Assert.That(flow.HasConflict,Is.True);Assert.That(store.writes,Is.Zero);Assert.That(WorkshopRestoreSnapshot.Parse(payload).Coins,Is.EqualTo(999));}
        [Test]public async Task PriorPhoneBackupOwnerCanUpgradeToAutomaticSaving()
        {owner="alice";store.remote=Remote(payload,0,latest:false);Change(150);await flow.TickAsync();Assert.That(store.writes,Is.EqualTo(1));Assert.That(state.revision,Is.EqualTo(1));}
        [Test]public async Task PurchaseConfirmationRequiresTheCurrentServerConfirmedSnapshot()
        {
            Assert.That(flow.CurrentSnapshotConfirmed("alice"),Is.False);
            await flow.TickAsync();Assert.That(flow.CurrentSnapshotConfirmed("alice"),Is.True);
            Change(200);Assert.That(flow.CurrentSnapshotConfirmed("alice"),Is.False);
            await flow.TickAsync(true);Assert.That(flow.CurrentSnapshotConfirmed("alice"),Is.True);
            Assert.That(flow.CurrentSnapshotConfirmed("bob"),Is.False);
        }
        [Test]public async Task AnotherDeviceAdvancingTheRevisionPausesSaving()
        {await flow.TickAsync();var first=store.remote;Change(200);store.remote=Remote(payload,2);payload=first.Payload;Change(90);await flow.TickAsync(true);Assert.That(flow.HasConflict,Is.True);Assert.That(store.writes,Is.EqualTo(1));Assert.That(WorkshopRestoreSnapshot.Parse(store.remote.Payload).Coins,Is.EqualTo(200));}
        [Test]public async Task IdenticalRemoteStateCanBeAcknowledgedWithoutReplenishingAnything()
        {store.remote=Remote(payload,9);await flow.TickAsync();Assert.That(store.writes,Is.Zero);Assert.That(state.revision,Is.EqualTo(9));Assert.That(owner,Is.EqualTo("alice"));}
        [Test]public async Task OfflineReadLeavesLocalProgressUntouchedAndNeverClaimsSaved()
        {store.read=()=>Task.FromException<WorkshopCloudRestoreProof>(new IOException());string before=payload;await flow.TickAsync();Assert.That(store.writes,Is.Zero);Assert.That(state,Is.Null);Assert.That(payload,Is.EqualTo(before));Assert.That(flow.Message,Does.Not.Contain("Saved to your account"));}
        [Test]public async Task RulesFailureExplainsSetupWithoutClaimingSuccess()
        {store.read=()=>Task.FromException<WorkshopCloudRestoreProof>(new WorkshopCloudAccessException());await flow.TickAsync();Assert.That(flow.Message,Does.Contain("Firebase setup"));Assert.That(state,Is.Null);}
        [Test]public async Task FailedWriteKeepsADurableIntentForRetry()
        {store.write=(u,p,d,r)=>Task.FromException<WorkshopCloudRestoreProof>(new IOException());await flow.TickAsync();Assert.That(state.pendingRevision,Is.Zero);Assert.That(state.pendingDigest,Is.EqualTo(WorkshopInitialCloudBackup.Digest(payload)));Assert.That(state.revision,Is.EqualTo(-1));Assert.That(owner,Is.Empty);}
        [Test]public async Task AmbiguousCommitIsRecoveredAfterRestartBeforeUploadingNewerLocalChanges()
        {
            store.write=(u,p,d,r)=>{store.remote=Remote(p,r+1);return Task.FromException<WorkshopCloudRestoreProof>(new IOException());};
            await flow.TickAsync();Assert.That(state.pendingRevision,Is.Zero);Change(88);store.write=null;flow=Make();await flow.TickAsync();
            Assert.That(state.revision,Is.EqualTo(2));Assert.That(state.pendingRevision,Is.EqualTo(-1));Assert.That(WorkshopRestoreSnapshot.Parse(store.remote.Payload).Coins,Is.EqualTo(88));
        }
        [Test]public async Task AnotherDevicesWriteAfterAnAmbiguousCommitIsNeverOverwritten()
        {store.write=(u,p,d,r)=>{store.remote=Remote(p,r+1);return Task.FromException<WorkshopCloudRestoreProof>(new IOException());};await flow.TickAsync();Change(777);store.remote=Remote(payload,2);Change(88);store.write=null;flow=Make();await flow.TickAsync();Assert.That(flow.HasConflict,Is.True);Assert.That(store.writes,Is.EqualTo(1));}
        [Test]public async Task FailureToPersistIntentPreventsAnyCloudWrite()
        {persistFails=true;await flow.TickAsync();Assert.That(store.writes,Is.Zero);Assert.That(owner,Is.Empty);}
        [Test]public async Task ChangeDuringReadDoesNotCreateAFalseFullySavedStatus()
        {store.read=()=>{Change(90);return Task.FromResult<WorkshopCloudRestoreProof>(null);};await flow.TickAsync();Assert.That(flow.Message,Does.Contain("pending"));store.read=null;await flow.TickAsync();Assert.That(WorkshopRestoreSnapshot.Parse(store.remote.Payload).Coins,Is.EqualTo(90));}
        [Test]public async Task AccountChangeDuringReadCannotWriteOrBind()
        {store.read=()=>{uid="bob";return Task.FromResult<WorkshopCloudRestoreProof>(null);};await flow.TickAsync();Assert.That(store.writes,Is.Zero);Assert.That(owner,Is.Empty);}
        [Test]public async Task AccountChangeAfterWriteCannotAcknowledgeForTheNewUser()
        {store.write=(u,p,d,r)=>{uid="bob";return Task.FromResult(Remote(p,r+1));};await flow.TickAsync();Assert.That(state.revision,Is.EqualTo(-1));Assert.That(owner,Is.Empty);Assert.That(flow.StatusFor("bob"),Does.Not.Contain("Saved to your account"));}
        [Test]public async Task WrongUserOrDamagedRemoteProofCannotBeRestoredOrOverwritten()
        {foreach(var proof in new[]{Remote(payload,1,"bob"),new WorkshopCloudRestoreProof("alice",payload,"bad",DateTime.UtcNow,1,true)}){store.remote=proof;await flow.TickAsync(true);Assert.That(store.writes,Is.Zero);Assert.That(state,Is.Null);}}
        [Test]public async Task DurableRestoreDigestRecoversTheAcknowledgementAfterAnInterruptedRestart()
        {store.remote=Remote(payload,5);restored="alice:"+store.remote.Digest;owner="alice";Change(90);await flow.TickAsync();Assert.That(state.revision,Is.EqualTo(6));Assert.That(WorkshopRestoreSnapshot.Parse(store.remote.Payload).Coins,Is.EqualTo(90));}
        [Test]public async Task ConfirmedRestoreSetsTheCorrectBaseBeforeSubsequentPlay()
        {store.remote=Remote(payload,5);flow.AcknowledgeRestore(store.remote);Change(70);await flow.TickAsync();Assert.That(state.revision,Is.EqualTo(6));Assert.That(WorkshopRestoreSnapshot.Parse(store.remote.Payload).Coins,Is.EqualTo(70));}
        [Test]public async Task CloudDeletionOrRollbackCannotSilentlyReplaceKnownNewerProgress()
        {await flow.TickAsync();Change(80);store.remote=null;await flow.TickAsync();Assert.That(flow.HasConflict,Is.True);Assert.That(store.writes,Is.EqualTo(1));}
        [Test]public async Task OverlappingTicksStartOnlyOneOperation()
        {var pending=new TaskCompletionSource<WorkshopCloudRestoreProof>();store.read=()=>pending.Task;var task=flow.TickAsync();await flow.TickAsync(true);Assert.That(store.reads,Is.EqualTo(1));pending.SetResult(null);await task;Assert.That(store.writes,Is.EqualTo(1));}
        [Test]public async Task ProfileOnlyChangesAreSavedEvenWithoutCompletingAnotherBoard()
        {await flow.TickAsync();var save=RestoreFixture.Save();save.entries.Add(new WorkshopLocalSaveBackup.Entry {key=WorkshopPlayerProfile.NameKey,text="New player name"});payload=JsonUtility.ToJson(save);await flow.TickAsync();Assert.That(store.writes,Is.EqualTo(2));Assert.That(store.remote.Payload,Does.Contain("New player name"));}
        [Test]public async Task InterruptedFirstSaveReservesTheProfileAcrossAnAccountSwitch()
        {store.write=(u,p,d,r)=>Task.FromException<WorkshopCloudRestoreProof>(new IOException());await flow.TickAsync();Assert.That(owner,Is.Empty);Assert.That(reserved,Is.EqualTo("alice"));uid="bob";store.write=null;flow=Make();await flow.TickAsync(true);Assert.That(flow.HasConflict,Is.True);Assert.That(store.writes,Is.EqualTo(1));Assert.That(store.reads,Is.EqualTo(1));}
        [Test]public async Task PendingAccountDeletionStopsUploadsAndExplainsTheRequest()
        {store.read=()=>Task.FromException<WorkshopCloudRestoreProof>(new WorkshopDeletionPendingException());await flow.TickAsync();Assert.That(flow.DeletionFor("alice"),Is.True);Assert.That(flow.DeletionFor("bob"),Is.False);Assert.That(store.writes,Is.Zero);Assert.That(flow.Message,Does.Contain("deletion has been requested"));uid=null;await flow.TickAsync();Assert.That(flow.DeletionRequested,Is.False);}
    }
}
