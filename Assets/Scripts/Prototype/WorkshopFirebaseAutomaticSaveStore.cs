using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Firebase.Auth;
using Firebase.Firestore;

namespace ScrewPuzzle
{
    public sealed class WorkshopFirebaseAutomaticSaveStore:IWorkshopAutomaticSaveStore
    {
        public const string SaveKind="latest-local-v1";
        private static void RequireOwner(string uid){var user=FirebaseAuth.DefaultInstance.CurrentUser;if(user==null || user.IsAnonymous || user.UserId!=uid)throw new OperationCanceledException();}
        private static DocumentReference Document(string uid)=>FirebaseFirestore.DefaultInstance.Collection("players").Document(uid).Collection("backups").Document("latest");
        private static WorkshopCloudRestoreProof Decode(DocumentSnapshot doc,string uid)
        {
            if(!doc.Exists)return null;
            if(doc.ToDictionary().Count!=6 || doc.GetValue<long>("schemaVersion")!=1 || doc.GetValue<string>("saveKind")!=SaveKind)throw new IOException();
            string payload=doc.GetValue<string>("payload"),digest=doc.GetValue<string>("sha256");long revision=doc.GetValue<long>("revision");
            WorkshopRestoreSnapshot.Parse(payload);
            if(revision<1 || revision>int.MaxValue || WorkshopInitialCloudBackup.Digest(payload)!=digest)throw new IOException();
            return new WorkshopCloudRestoreProof(uid,payload,digest,doc.GetValue<Timestamp>("updatedAt").ToDateTime(),revision,true);
        }
        public async Task<WorkshopCloudRestoreProof> ReadAsync(string user)
        {
            RequireOwner(user);
            try
            {
                var deletion=await FirebaseFirestore.DefaultInstance.Collection("accountDeletionRequests").Document(user).GetSnapshotAsync(Source.Server);RequireOwner(user);
                if(deletion.Exists)throw new WorkshopDeletionPendingException();
                var doc=await Document(user).GetSnapshotAsync(Source.Server);RequireOwner(user);
                if(doc.Exists)return Decode(doc,user);
                return await new WorkshopFirebaseInitialBackupStore().ReadAsync(user);
            }
            catch(FirestoreException error) when(error.ErrorCode==FirestoreError.PermissionDenied){throw new WorkshopCloudAccessException();}
        }
        public async Task<WorkshopCloudRestoreProof> WriteAsync(string user,string payload,string digest,long expectedRevision)
        {
            RequireOwner(user);WorkshopRestoreSnapshot.Parse(payload);
            if(expectedRevision<0 || expectedRevision>=int.MaxValue || WorkshopInitialCloudBackup.Digest(payload)!=digest)throw new IOException();
            var doc=Document(user);
            try
            {
                await FirebaseFirestore.DefaultInstance.RunTransactionAsync(async transaction=>{
                    RequireOwner(user);var previous=await transaction.GetSnapshotAsync(doc);
                    long revision=previous.Exists?Decode(previous,user).Revision:0;
                    if(revision!=expectedRevision)throw new WorkshopCloudConflictException();
                    transaction.Set(doc,new Dictionary<string,object> {{"schemaVersion",1},{"saveKind",SaveKind},{"payload",payload},{"sha256",digest},{"revision",revision+1},{"updatedAt",FieldValue.ServerTimestamp}});
                    return true;
                });
                RequireOwner(user);var proof=Decode(await doc.GetSnapshotAsync(Source.Server),user);RequireOwner(user);
                if(proof==null || proof.Revision!=expectedRevision+1 || proof.Digest!=digest)throw new WorkshopCloudConflictException();
                return proof;
            }
            catch(FirestoreException error) when(error.ErrorCode==FirestoreError.PermissionDenied){throw new WorkshopCloudAccessException();}
        }
    }
}
