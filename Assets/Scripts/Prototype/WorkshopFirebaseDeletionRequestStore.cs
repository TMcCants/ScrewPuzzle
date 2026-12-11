using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Firebase.Auth;
using Firebase.Firestore;

namespace ScrewPuzzle
{
    public sealed class WorkshopFirebaseDeletionRequestStore:IWorkshopDeletionRequestStore
    {
        private static void RequireUser(string uid)
        {var user=FirebaseAuth.DefaultInstance.CurrentUser;if(user==null || user.IsAnonymous || user.UserId!=uid)throw new OperationCanceledException();}
        public async Task<WorkshopDeletionReceipt> SubmitAndVerifyAsync(string uid)
        {
            RequireUser(uid);var db=FirebaseFirestore.DefaultInstance;var document=db.Collection("accountDeletionRequests").Document(uid);
            await db.RunTransactionAsync(async tx=>{
                RequireUser(uid);var existing=await tx.GetSnapshotAsync(document);
                if(!existing.Exists)tx.Set(document,new Dictionary<string,object> {{"schemaVersion",1},{"status","pending"},{"requestedAt",FieldValue.ServerTimestamp}});
                return true;
            });
            RequireUser(uid);var proof=await document.GetSnapshotAsync(Source.Server);RequireUser(uid);
            if(!proof.Exists || proof.GetValue<long>("schemaVersion")!=1)throw new IOException("Request not verified.");
            string status=proof.GetValue<string>("status");if(status!="pending" && status!="completed")throw new IOException("Unsupported request status.");
            return new WorkshopDeletionReceipt(uid,proof.GetValue<Timestamp>("requestedAt").ToDateTime(),status=="completed");
        }
    }
    public sealed class WorkshopDeletionPendingException:Exception {}
}
