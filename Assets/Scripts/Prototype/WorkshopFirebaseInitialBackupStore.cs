using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Firebase.Auth;
using Firebase.Firestore;

namespace ScrewPuzzle
{
    public sealed class WorkshopFirebaseInitialBackupStore:IWorkshopInitialBackupStore,IWorkshopCloudRestoreStore
    {
        private static void RequireOwner(string uid)
        {
            var user=FirebaseAuth.DefaultInstance.CurrentUser;
            if(user==null || user.IsAnonymous || user.UserId!=uid)throw new OperationCanceledException();
        }
        public async Task<WorkshopCloudRestoreProof> ReadAsync(string userId)
        {
            RequireOwner(userId);
            try
            {
                var proof=await FirebaseFirestore.DefaultInstance.Collection("players").Document(userId).Collection("backups").Document("initial").GetSnapshotAsync(Source.Server);
                RequireOwner(userId);
                if(!proof.Exists)return null;
                if(proof.ToDictionary().Count!=5 || proof.GetValue<long>("schemaVersion")!=1 || proof.GetValue<string>("saveKind")!=WorkshopInitialCloudBackup.SaveKind)throw new IOException("Unsupported backup.");
                string payload=proof.GetValue<string>("payload"),digest=proof.GetValue<string>("sha256");
                if(string.IsNullOrEmpty(payload) || Encoding.UTF8.GetByteCount(payload)>WorkshopInitialCloudBackup.MaximumPayloadBytes || WorkshopInitialCloudBackup.Digest(payload)!=digest)throw new IOException("Invalid backup.");
                return new WorkshopCloudRestoreProof(userId,payload,digest,proof.GetValue<Timestamp>("createdAt").ToDateTime());
            }
            catch(FirestoreException error) when(error.ErrorCode==FirestoreError.PermissionDenied){throw new WorkshopCloudAccessException();}
        }
        public async Task<WorkshopInitialBackupReceipt> CreateAndVerifyAsync(string userId,string payload,string sha256)
        {
            RequireOwner(userId);
            var db=FirebaseFirestore.DefaultInstance;
            var document=db.Collection("players").Document(userId).Collection("backups").Document("initial");
            try
            {
                bool created=await db.RunTransactionAsync(async transaction=>{
                    RequireOwner(userId);
                    var existing=await transaction.GetSnapshotAsync(document);
                    if(existing.Exists)return false;
                    transaction.Set(document,new Dictionary<string,object> {
                        {"schemaVersion",1},{"saveKind",WorkshopInitialCloudBackup.SaveKind},{"payload",payload},
                        {"sha256",sha256},{"createdAt",FieldValue.ServerTimestamp}
                    });
                    return true;
                });
                RequireOwner(userId);
                // A server read, not an offline cache entry, is required before showing success.
                var proof=await document.GetSnapshotAsync(Source.Server);
                RequireOwner(userId);
                if(!proof.Exists || proof.GetValue<long>("schemaVersion")!=1 || proof.GetValue<string>("saveKind")!=WorkshopInitialCloudBackup.SaveKind)throw new IOException("Invalid backup.");
                string savedPayload=proof.GetValue<string>("payload"),savedHash=proof.GetValue<string>("sha256");
                if(string.IsNullOrEmpty(savedPayload) || Encoding.UTF8.GetByteCount(savedPayload)>WorkshopInitialCloudBackup.MaximumPayloadBytes || WorkshopInitialCloudBackup.Digest(savedPayload)!=savedHash)throw new IOException("Backup integrity check failed.");
                if(created && savedHash!=sha256)throw new IOException("Backup did not match this snapshot.");
                return new WorkshopInitialBackupReceipt(created,proof.GetValue<Timestamp>("createdAt").ToDateTime());
            }
            catch(FirestoreException error) when(error.ErrorCode==FirestoreError.PermissionDenied){throw new WorkshopCloudAccessException();}
        }
    }
}
