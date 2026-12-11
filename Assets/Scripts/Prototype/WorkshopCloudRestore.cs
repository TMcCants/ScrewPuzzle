using System;
using System.IO;
using System.Threading.Tasks;

namespace ScrewPuzzle
{
    public sealed class WorkshopCloudRestoreProof
    {
        public readonly string UserId,Payload,Digest;public readonly DateTime CreatedUtc;public readonly long Revision;public readonly bool IsLatest;
        public WorkshopCloudRestoreProof(string user,string payload,string digest,DateTime createdUtc,long revision=0,bool isLatest=false){UserId=user;Payload=payload;Digest=digest;CreatedUtc=createdUtc;Revision=revision;IsLatest=isLatest;}
    }
    public interface IWorkshopCloudRestoreStore {Task<WorkshopCloudRestoreProof> ReadAsync(string user);}
    public sealed class WorkshopCloudRestore
    {
        private readonly IWorkshopCloudRestoreStore store;
        private readonly Func<string> user,owner,localFingerprint;
        private readonly Func<bool> fresh;
        private readonly Action<string,string,string,string> apply;
        public Action<WorkshopCloudRestoreProof> AfterRestore;
        private WorkshopCloudRestoreProof pending;
        private string reviewedLocal,lastUser;
        private int generation;
        public bool IsBusy {get;private set;}
        public bool NeedsRecovery {get;private set;}
        public bool Restored {get;private set;}
        public bool CanConfirm=>pending!=null && !IsBusy && !NeedsRecovery;
        public string Message {get;private set;}="Restore your saved game to its last cloud save. Purchases are not processed by this button.";
        public WorkshopCloudRestore(IWorkshopCloudRestoreStore store,Func<string> user,Func<string> owner,Func<string> localFingerprint,Func<bool> fresh,Action<string,string,string,string> apply)
        {this.store=store;this.user=user;this.owner=owner;this.localFingerprint=localFingerprint;this.fresh=fresh;this.apply=apply;}
        public string StatusFor(string uid)=>uid==lastUser?Message:"Restore your saved game to its last cloud save. Purchases are not processed by this button.";
        private bool Eligible(string uid)=>!string.IsNullOrEmpty(uid) && (string.IsNullOrEmpty(owner()) || owner()==uid) && fresh() && !Restored;
        public async Task CheckAsync()
        {
            if(IsBusy || NeedsRecovery)return;pending=null;string uid=user();lastUser=uid;
            if(!Eligible(uid)){Message="Restore is available on a fresh installation only. Your existing progress stays on this device.";return;}
            int request=++generation;IsBusy=true;Message="Checking your backup online…";
            try
            {
                string baseline=localFingerprint();var proof=await store.ReadAsync(uid);
                if(request!=generation)return;
                if(user()!=uid)throw new OperationCanceledException();
                if(!Eligible(uid) || baseline!=localFingerprint())throw new IOException();
                if(proof==null){Message="No saved game was found for this account. Local progress is unchanged.";return;}
                if(proof.UserId!=uid || string.IsNullOrEmpty(proof.Payload) || WorkshopInitialCloudBackup.Digest(proof.Payload)!=proof.Digest)throw new IOException();
                var save=WorkshopRestoreSnapshot.Parse(proof.Payload);
                pending=proof;reviewedLocal=baseline;
                Message=(proof.IsLatest?"LAST CLOUD SAVE • ":"INITIAL BACKUP • ")+proof.CreatedUtc.ToLocalTime().ToString("g")+"\nBoards completed: "+save.Completed+" • Coins: "+save.Coins+"\nBrooms: "+save.Brooms+" • Magnets: "+save.Magnets+" • Drills: "+save.Drills+"\nOnly this snapshot will be restored. Later play is not included.";
            }
            catch(OperationCanceledException){Message="The account changed. Nothing was restored.";}
            catch(WorkshopCloudAccessException){Message="Could not access this account's backup. Local progress is unchanged.";}
            catch{Message="Could not verify a compatible backup. Local progress is unchanged. Reconnect and try again.";}
            finally{IsBusy=false;}
        }
        public void Cancel(){if(NeedsRecovery)return;generation++;pending=null;Message="Restore cancelled. Local progress is unchanged.";}
        internal void RecoveryCompleted(){NeedsRecovery=false;Restored=true;pending=null;Message="Your interrupted restore finished safely. Automatic cloud saving is not enabled yet.";}
        public void Confirm()
        {
            if(!CanConfirm)return;var proof=pending;pending=null;
            if(user()!=proof.UserId || !Eligible(proof.UserId) || localFingerprint()!=reviewedLocal){Message="Local progress or account changed. Nothing was restored. Check again.";return;}
            IsBusy=true;
            try
            {
                apply(proof.UserId,proof.Payload,proof.Digest,reviewedLocal);
                Restored=true;Message="Saved game restored. Coins and tools were replaced, never added.";
                // Preference replacement has committed. If acknowledgement fails, the durable
                // restored digest lets the next sync reconcile without repeating restoration.
                try{AfterRestore?.Invoke(proof);}catch{}
            }
            catch{NeedsRecovery=WorkshopRestoreCommit.RecoveryBlocked;Message=NeedsRecovery?"Restore was interrupted. Restart the game to finish safely before playing.":"Restore could not finish. Your local safety copy is protected. Check again.";}
            finally{IsBusy=false;}
        }
    }
}
