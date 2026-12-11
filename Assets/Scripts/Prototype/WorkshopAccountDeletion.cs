using System;
using System.Threading.Tasks;

namespace ScrewPuzzle
{
    [Serializable]public sealed class WorkshopDeletionIntent {public int version=1,phase;public string userId;}
    public sealed class WorkshopDeletionReceipt
    {
        public readonly string UserId;public readonly DateTime RequestedUtc;public readonly bool Completed;
        public WorkshopDeletionReceipt(string uid,DateTime requested,bool completed=false){UserId=uid;RequestedUtc=requested;Completed=completed;}
    }
    public interface IWorkshopDeletionRequestStore {Task<WorkshopDeletionReceipt> SubmitAndVerifyAsync(string uid);}
    public interface IWorkshopDeletionJournal
    {WorkshopDeletionIntent Read();void Write(WorkshopDeletionIntent intent);void Clear();}
    // A deletion request is not a promise that an operator has already deleted the cloud account.
    public sealed class WorkshopAccountDeletion
    {
        private readonly IWorkshopDeletionRequestStore store;
        private readonly IWorkshopDeletionJournal journal;
        private readonly Func<string> user,owner;
        private readonly Func<bool> otherBusy;
        private readonly Func<string,Task> reauthenticate,signOut;
        private readonly Action<string> clearLocal;
        private WorkshopDeletionIntent pending;private string reviewedUser;
        private bool corrupt;
        public bool IsBusy {get;private set;}
        public bool Reviewing {get;private set;}
        public bool Submitted {get;private set;}
        public bool HoldsSaving=>Reviewing || IsBusy || pending!=null || corrupt;
        public bool BlocksGameplay=>pending!=null || corrupt;
        public bool CanConfirm=>Reviewing && pending==null && !IsBusy && !otherBusy();
        public bool CanCancel=>!IsBusy && !corrupt && (pending==null || pending.phase==0);
        public bool NeedsIdentity=>pending!=null && pending.phase<2;
        public string Message {get;private set;}="Request deletion of your Unscrew Wonders account and cloud saves.";
        public WorkshopAccountDeletion(IWorkshopDeletionRequestStore store,IWorkshopDeletionJournal journal,Func<string> user,Func<string> owner,
            Func<bool> otherBusy,Func<string,Task> reauthenticate,Action<string> clearLocal,Func<string,Task> signOut)
        {
            this.store=store;this.journal=journal;this.user=user;this.owner=owner;this.otherBusy=otherBusy;this.reauthenticate=reauthenticate;this.clearLocal=clearLocal;this.signOut=signOut;
            try{pending=journal.Read();if(pending!=null && (pending.version!=1 || string.IsNullOrEmpty(pending.userId) || pending.phase<0 || pending.phase>2))throw new InvalidOperationException();}
            catch{corrupt=true;Message="A deletion request needs support before this device can sync again. Contact info@lunyxinteractivestudios.com. Keep this installation.";}
            if(pending!=null)Message="A confirmed deletion request needs to finish. Saving is paused. Tap RETRY REQUEST; your Google account will not be deleted.";
        }
        private bool Matches(string uid)=>!string.IsNullOrEmpty(uid) && user()==uid && (string.IsNullOrEmpty(owner()) || owner()==uid);
        public void Review()
        {
            if(BlocksGameplay || IsBusy)return;Submitted=false;string uid=user();
            if(!Matches(uid)){Message="Sign in with the account linked to this device to request deletion.";return;}
            reviewedUser=uid;Reviewing=true;
            Message="Delete your Unscrew Wonders account and cloud saves?\nWe process requests within 7 days.\nAfter the request is confirmed online, this device's saved progress, settings and safety copies will be removed and you will be signed out.\nYour Google account is not deleted.\nType DELETE to confirm.";
        }
        public void Cancel()
        {
            if(!CanCancel)return;
            try{if(pending!=null)journal.Clear();pending=null;Reviewing=false;reviewedUser=null;Message="Deletion cancelled. Your account and progress are unchanged.";}
            catch{Message="Could not cancel the local request safely. Saving stays paused; contact support.";}
        }
        public async Task ConfirmAsync(string confirmation)
        {
            if(!CanConfirm || confirmation!="DELETE")return;
            if(!Matches(reviewedUser)){Reviewing=false;Message="The account changed. Nothing was requested or removed.";return;}
            pending=new WorkshopDeletionIntent {userId=reviewedUser,phase=0};
            try{journal.Write(pending);}catch{Message="Could not protect the deletion request locally. No request was sent. Contact support before continuing.";return;}
            await RetryAsync();
        }
        public async Task RetryAsync()
        {
            if(IsBusy || corrupt || pending==null || otherBusy())return;
            IsBusy=true;Reviewing=false;Submitted=false;
            try
            {
                string uid=pending.userId;
                if(pending.phase<2)
                {
                    if(!Matches(uid))throw new OperationCanceledException();
                    Message="Confirm your Google identity to submit this deletion request…";
                    await reauthenticate(uid);
                    if(!Matches(uid))throw new OperationCanceledException();
                    pending.phase=1;journal.Write(pending); // Ambiguous network outcomes must be retried, not silently cancelled.
                    Message="Submitting and verifying your deletion request online…";
                    var receipt=await store.SubmitAndVerifyAsync(uid);
                    if(!Matches(uid) || receipt==null || receipt.UserId!=uid)throw new OperationCanceledException();
                    pending.phase=2;journal.Write(pending);
                }
                Message="Deletion requested. Removing the saved copy on this device…";
                clearLocal(uid);await signOut(uid);
                journal.Clear();pending=null;Submitted=true;
                Message="Deletion requested. This device's progress and safety copies were removed, and you are signed out.\nYour account and cloud saves will be deleted within 7 days.\nYour Google account is unchanged.\nQuestions: info@lunyxinteractivestudios.com";
            }
            catch(OperationCanceledException)
            {
                if(pending!=null && pending.phase==0)
                {try{journal.Clear();pending=null;Message="Identity confirmation cancelled. No deletion request was sent and your progress is unchanged.";}catch{Message="Could not close the local request. Saving stays paused; retry or contact support.";}}
                else Message="The request may already be recorded. Saving stays paused. Sign in with the original account and retry, or contact support.";
            }
            catch{Message="Could not finish the deletion request. Saving stays paused and no deletion completion is claimed. Keep this installation and tap RETRY REQUEST while online.";}
            finally{IsBusy=false;}
        }
    }
}
