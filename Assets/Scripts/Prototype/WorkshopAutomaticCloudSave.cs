using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace ScrewPuzzle
{
    public interface IWorkshopAutomaticSaveStore:IWorkshopCloudRestoreStore
    {
        Task<WorkshopCloudRestoreProof> WriteAsync(string user,string payload,string digest,long expectedRevision);
    }
    public sealed class WorkshopCloudConflictException:Exception {}
    [Serializable]public sealed class WorkshopCloudSyncState
    {
        public int version=1;public long revision=-1,pendingRevision=-1;
        public string fingerprint,savedUtc,pendingDigest,pendingFingerprint;
    }
    // Optimistic concurrency, with a durable write intent for ambiguous network failures.
    public sealed class WorkshopAutomaticCloudSave
    {
        private readonly IWorkshopAutomaticSaveStore store;
        private readonly Func<string> user,owner,capture,restored;
        private readonly Func<bool> fresh;
        private readonly Func<string,WorkshopCloudSyncState> load;
        private readonly Action<string,WorkshopCloudSyncState> persist;
        private readonly Action<string> bind;
        private string lastUser,offeredUser;
        private DateTime nextPoll;
        public bool IsBusy {get;private set;}
        public bool ContinueAvailable {get;private set;}
        public bool HasConflict {get;private set;}
        public bool DeletionRequested {get;private set;}
        public bool DeletionFor(string uid)=>DeletionRequested && uid==lastUser;
        public string Message {get;private set;}="Sign in to save your progress to your account.";
        public WorkshopAutomaticCloudSave(IWorkshopAutomaticSaveStore store,Func<string> user,Func<string> owner,Func<string> capture,Func<bool> fresh,
            Func<string,WorkshopCloudSyncState> load,Action<string,WorkshopCloudSyncState> persist,Action<string> bind,Func<string> restored)
        {this.store=store;this.user=user;this.owner=owner;this.capture=capture;this.fresh=fresh;this.load=load;this.persist=persist;this.bind=bind;this.restored=restored;}
        public string StatusFor(string uid)=>string.IsNullOrEmpty(uid)?"Sign in to save your progress to your account.":uid==lastUser?Message:"Checking cloud saving…";
        public bool CurrentSnapshotConfirmed(string uid)
        {
            if(string.IsNullOrEmpty(uid) || uid!=user() || IsBusy || HasConflict || ContinueAvailable || DeletionRequested)return false;
            try{var state=load(uid);return state!=null && state.revision>0 && state.pendingRevision<0 && state.fingerprint==Fingerprint(WorkshopRestoreSnapshot.Parse(capture()).Save);}catch{return false;}
        }
        public bool TakeContinueOffer(){if(!ContinueAvailable || offeredUser==lastUser)return false;offeredUser=lastUser;return true;}
        public void AcknowledgeRestore(WorkshopCloudRestoreProof proof)
        {
            if(proof==null || user()!=proof.UserId)throw new OperationCanceledException();
            var save=WorkshopRestoreSnapshot.Parse(proof.Payload);
            persist(proof.UserId,new WorkshopCloudSyncState {revision=proof.Revision,fingerprint=Fingerprint(save.Save),savedUtc=proof.CreatedUtc.ToString("O")});
            ContinueAvailable=false;HasConflict=false;nextPoll=DateTime.MinValue;
        }
        public async Task TickAsync(bool force=false)
        {
            if(IsBusy)return;string uid=user();
            if(string.IsNullOrEmpty(uid)){lastUser=null;ContinueAvailable=false;HasConflict=false;DeletionRequested=false;offeredUser=null;return;}
            if(lastUser!=uid){lastUser=uid;ContinueAvailable=false;HasConflict=false;DeletionRequested=false;nextPoll=DateTime.MinValue;offeredUser=null;}
            if(!string.IsNullOrEmpty(owner()) && owner()!=uid){HasConflict=true;Message="This device's progress belongs to another account. Sign into that account to save it.";return;}
            IsBusy=true;
            try
            {
                string payload=capture();var local=WorkshopRestoreSnapshot.Parse(payload);string fingerprint=Fingerprint(local.Save);
                var state=load(uid)??new WorkshopCloudSyncState();if(state.version!=1 || state.revision< -1)throw new IOException();
                if(!force && state.fingerprint==fingerprint && DateTime.UtcNow<nextPoll)return;
                Message="Saving to your account…";
                var remote=await store.ReadAsync(uid);RequireUser(uid);DeletionRequested=false;
                if(remote!=null)
                {
                    Validate(remote,uid);string remoteFingerprint=Fingerprint(WorkshopRestoreSnapshot.Parse(remote.Payload).Save);
                    bool recoveredIntent=state.pendingRevision>=0 && remote.IsLatest && remote.Revision==state.pendingRevision+1 && remote.Digest==state.pendingDigest;
                    bool recoveredRestore=state.revision<0 && restored()==uid+":"+remote.Digest;
                    bool same=remoteFingerprint==fingerprint;
                    bool unchangedBase=state.revision==remote.Revision && state.fingerprint==remoteFingerprint;
                    bool legacyOwner=state.revision<0 && !remote.IsLatest && owner()==uid;
                    if(state.revision<0 && fresh() && !same && !recoveredRestore)
                    {ContinueAvailable=true;HasConflict=false;Message="A saved game was found. Continue your saved game before playing on this device.";return;}
                    if(!same && !unchangedBase && !recoveredIntent && !recoveredRestore && !legacyOwner)
                    {Conflict();return;}
                    state.revision=remote.Revision;state.fingerprint=remoteFingerprint;state.savedUtc=remote.CreatedUtc.ToString("O");ClearIntent(state);
                    bind(uid);persist(uid,state);
                    if(same){ContinueAvailable=false;HasConflict=false;Report(state,fingerprint);nextPoll=DateTime.UtcNow.AddSeconds(60);return;}
                }
                else if(state.revision>0){Conflict();return;}
                // Check again after the network read: don't upload to a different signed-in account.
                RequireUser(uid);
                long expected=Math.Max(0,state.revision);
                state.pendingRevision=expected;state.pendingDigest=WorkshopInitialCloudBackup.Digest(payload);state.pendingFingerprint=fingerprint;
                persist(uid,state); // Durable before the transaction; never an offline Firestore queued write.
                var proof=await store.WriteAsync(uid,payload,state.pendingDigest,expected);RequireUser(uid);Validate(proof,uid);
                if(!proof.IsLatest || proof.Revision!=expected+1 || proof.Digest!=state.pendingDigest)throw new WorkshopCloudConflictException();
                state.revision=proof.Revision;state.fingerprint=fingerprint;state.savedUtc=proof.CreatedUtc.ToString("O");ClearIntent(state);
                bind(uid);persist(uid,state);ContinueAvailable=false;HasConflict=false;nextPoll=DateTime.UtcNow.AddSeconds(60);
                Report(state,fingerprint);
            }
            catch(WorkshopDeletionPendingException){DeletionRequested=true;ContinueAvailable=false;Message="Account deletion has been requested. Cloud saving is stopped. Contact info@lunyxinteractivestudios.com for help.";}
            catch(WorkshopCloudConflictException){Conflict();}
            catch(WorkshopCloudAccessException){Message="Cloud saving needs Firebase setup. Your progress is saved on this device.";}
            catch(OperationCanceledException){Message="The account changed. Your local progress is protected.";}
            catch{Message="Cloud save pending. Your progress is saved on this device; reconnect to try again.";}
            finally{IsBusy=false;}
        }
        private void RequireUser(string uid){if(user()!=uid || (!string.IsNullOrEmpty(owner()) && owner()!=uid))throw new OperationCanceledException();}
        private static void Validate(WorkshopCloudRestoreProof proof,string uid)
        {if(proof==null || proof.UserId!=uid || proof.Revision<0 || proof.IsLatest && proof.Revision<1 || WorkshopInitialCloudBackup.Digest(proof.Payload)!=proof.Digest)throw new IOException();WorkshopRestoreSnapshot.Parse(proof.Payload);}
        private static void ClearIntent(WorkshopCloudSyncState state){state.pendingRevision=-1;state.pendingDigest=null;state.pendingFingerprint=null;}
        private void Conflict(){ContinueAvailable=false;HasConflict=true;Message="Different progress was saved on another device. Cloud saving is paused; this device's progress is protected. No saves were merged.";}
        private void Saved(WorkshopCloudSyncState state){Message="Saved to your account\nLast saved: "+DateTime.Parse(state.savedUtc).ToLocalTime().ToString("g");}
        private void Report(WorkshopCloudSyncState state,string fingerprint)
        {if(Fingerprint(WorkshopRestoreSnapshot.Parse(capture()).Save)==fingerprint)Saved(state);else Message="Changes are saved on this device. Cloud update pending.";}
        private static string Fingerprint(WorkshopLocalSaveBackup.Snapshot save)
        {return WorkshopInitialCloudBackup.Digest(JsonUtility.ToJson(new WorkshopLocalSaveBackup.Snapshot {createdUtc="",entries=save.entries.OrderBy(e=>e.key,StringComparer.Ordinal).ToList()}));}
    }
}
