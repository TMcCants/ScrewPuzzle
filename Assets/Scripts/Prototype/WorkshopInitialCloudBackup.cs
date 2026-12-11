using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ScrewPuzzle
{
    public sealed class WorkshopInitialBackupReceipt
    {
        public readonly bool Created;
        public readonly DateTime CreatedUtc;
        public WorkshopInitialBackupReceipt(bool created,DateTime createdUtc){Created=created;CreatedUtc=createdUtc;}
    }
    public interface IWorkshopInitialBackupStore
    {
        Task<WorkshopInitialBackupReceipt> CreateAndVerifyAsync(string userId,string payload,string sha256);
    }
    public sealed class WorkshopCloudAccessException:Exception {}
    public sealed class WorkshopInitialCloudBackup
    {
        public const int MaximumPayloadBytes=450000;
        public const string SaveKind="initial-local-v1";
        private readonly IWorkshopInitialBackupStore store;
        private readonly Func<string> currentUser,localOwner,capture;
        private readonly Action<string> bindOwner,protect;
        public bool IsBusy {get;private set;}
        public string LastUserId {get;private set;}
        public string Message {get;private set;}="Create one protected snapshot of this device.\nAutomatic saving comes next.";
        public WorkshopInitialBackupReceipt Verified {get;private set;}
        public WorkshopInitialCloudBackup(IWorkshopInitialBackupStore store,Func<string> currentUser,Func<string> localOwner,
            Func<string> capture,Action<string> bindOwner,Action<string> protect)
        {this.store=store;this.currentUser=currentUser;this.localOwner=localOwner;this.capture=capture;this.bindOwner=bindOwner;this.protect=protect;}
        public string StatusFor(string userId)=>LastUserId==userId?Message:"Create one protected snapshot of this device.\nAutomatic saving comes next.";
        public async Task CreateAsync()
        {
            if(IsBusy)return;
            string uid=currentUser();
            if(string.IsNullOrEmpty(uid)){Message="Connect your Google account first.";LastUserId=null;return;}
            LastUserId=uid;Verified=null;
            string owner=localOwner();
            if(!string.IsNullOrEmpty(owner) && owner!=uid){Message="This device's progress is linked to another account. Sign back into that account to back it up.";return;}
            IsBusy=true;Message="Creating and verifying your first cloud backup…";
            try
            {
                string payload=capture();
                if(string.IsNullOrEmpty(payload) || Encoding.UTF8.GetByteCount(payload)>MaximumPayloadBytes)throw new InvalidOperationException("Invalid snapshot size.");
                protect(payload);
                if(currentUser()!=uid)throw new OperationCanceledException();
                var receipt=await store.CreateAndVerifyAsync(uid,payload,Digest(payload));
                if(currentUser()!=uid)throw new OperationCanceledException();
                if(receipt==null)throw new InvalidOperationException("Backup was not verified.");
                bindOwner(uid);
                Verified=receipt;
                Message=(receipt.Created?"First backup verified: ":"Existing backup preserved: ")+receipt.CreatedUtc.ToLocalTime().ToString("g")+"\nThis is an initial snapshot. Newer changes remain on this device.";
            }
            catch(OperationCanceledException){Message="The account changed. Your local progress is unchanged. Please try again with the intended account.";}
            catch(WorkshopCloudAccessException){Message="Cloud access is not ready yet. Your local progress is unchanged. Check the Firebase rules setup.";}
            catch {Message="Could not create or verify a cloud backup. Your local progress is unchanged. Reconnect and try again.";}
            finally {IsBusy=false;}
        }
        public static string Digest(string payload)
        {
            using(var sha=SHA256.Create()){var bytes=sha.ComputeHash(Encoding.UTF8.GetBytes(payload));return BitConverter.ToString(bytes).Replace("-","").ToLowerInvariant();}
        }
    }
}
