using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ScrewPuzzle
{
    // A durable intent is completed before any gameplay is allowed after an interruption.
    public static class WorkshopRestoreCommit
    {
        internal const string EligibilityKey="ScrewPuzzle.Cloud.RestoreEligibility.v1";
        internal const string BaselineKey="ScrewPuzzle.Cloud.FreshBaseline.v1";
        internal const string RestoredKey="ScrewPuzzle.Cloud.Restored.v1";
        [Serializable]private sealed class Pending {public int version=1;public string user,payload,digest,before,beforeDigest;}
        public static bool RecoveryBlocked {get;private set;}
        private static string DirectoryPath=>Path.Combine(Application.persistentDataPath,"CloudRestore");
#if UNITY_EDITOR
        internal static string TestDirectory;
        internal static Action<string> TestCheckpoint;
#endif
        private static string DirectoryForJournal
        {
            get
            {
#if UNITY_EDITOR
                if(TestDirectory!=null)return TestDirectory;
#endif
                return DirectoryPath;
            }
        }
        private static string PendingPath=>Path.Combine(DirectoryForJournal,"pending.json");
        private static void Checkpoint(string name)
        {
#if UNITY_EDITOR
            TestCheckpoint?.Invoke(name);
#endif
        }
        public static bool BeginStartup()
        {
            try
            {
                Recover();
                if(!PlayerPrefs.HasKey(EligibilityKey))
                {
                    bool existing=WorkshopLocalSaveBackup.Capture().entries.Any(e=>WorkshopRestoreSnapshot.IsGameplayKey(e.key)) || !string.IsNullOrEmpty(WorkshopCloudBackupSafety.EffectiveOwner);
                    PlayerPrefs.SetString(EligibilityKey,existing?"existing":"initializing");PlayerPrefs.Save();
                }
                return true;
            }
            catch{RecoveryBlocked=true;return false;}
        }
        public static void FinishStartup()
        {
            if(PlayerPrefs.GetString(EligibilityKey)!="initializing")return;
            PlayerPrefs.SetString(BaselineKey,WorkshopRestoreSnapshot.Fingerprint(WorkshopLocalSaveBackup.Capture()));
            PlayerPrefs.SetString(EligibilityKey,"fresh");PlayerPrefs.Save();
        }
        public static bool IsFresh()=>!RecoveryBlocked && PlayerPrefs.GetString(EligibilityKey)=="fresh" &&
            !PlayerPrefs.HasKey(RestoredKey) && PlayerPrefs.GetString(BaselineKey)==WorkshopRestoreSnapshot.Fingerprint(WorkshopLocalSaveBackup.Capture());
        public static void Apply(string user,string payload,string digest,string expectedLocal)
        {
            if(RecoveryBlocked || File.Exists(PendingPath))throw new IOException("A restore must finish first.");
            WorkshopRestoreSnapshot.Parse(payload);
            if(string.IsNullOrEmpty(user) || WorkshopInitialCloudBackup.Digest(payload)!=digest || !IsFresh() || WorkshopRestoreSnapshot.Fingerprint(WorkshopLocalSaveBackup.Capture())!=expectedLocal ||
                (!string.IsNullOrEmpty(WorkshopCloudBackupSafety.EffectiveOwner) && WorkshopCloudBackupSafety.EffectiveOwner!=user))throw new IOException("Local progress changed.");
            string before=JsonUtility.ToJson(WorkshopLocalSaveBackup.Capture());
            WorkshopCloudBackupSafety.Protect(before); // An immutable safety copy precedes the journal and all preference edits.
            var intent=new Pending {user=user,payload=payload,digest=digest,before=before,beforeDigest=WorkshopInitialCloudBackup.Digest(before)};
            Directory.CreateDirectory(DirectoryForJournal);string temporary=Path.Combine(DirectoryForJournal,Guid.NewGuid().ToString("N")+".tmp");
            try{File.WriteAllText(temporary,JsonUtility.ToJson(intent));File.Move(temporary,PendingPath);}
            finally{if(File.Exists(temporary))File.Delete(temporary);}
            RecoveryBlocked=true;Checkpoint("staged");Recover();
        }
        public static void Recover()
        {
            if(!File.Exists(PendingPath)){RecoveryBlocked=false;return;}
            RecoveryBlocked=true;
            var intent=JsonUtility.FromJson<Pending>(File.ReadAllText(PendingPath));
            if(intent==null || intent.version!=1 || string.IsNullOrEmpty(intent.user) || string.IsNullOrEmpty(intent.before) ||
                WorkshopInitialCloudBackup.Digest(intent.before)!=intent.beforeDigest || WorkshopInitialCloudBackup.Digest(intent.payload)!=intent.digest)throw new IOException("Damaged restore journal.");
            var save=WorkshopRestoreSnapshot.Parse(intent.payload).Save;
            var owner=WorkshopCloudBackupSafety.EffectiveOwner;
            if(!string.IsNullOrEmpty(owner) && owner!=intent.user)throw new IOException("Restore ownership mismatch.");
            var entries=save.entries.ToDictionary(e=>e.key);
            foreach(var key in WorkshopLocalSaveBackup.KnownKeys())
            {
                if(!entries.TryGetValue(key.Key,out var entry))PlayerPrefs.DeleteKey(key.Key);
                else if(entry.isInteger)PlayerPrefs.SetInt(entry.key,entry.number);
                else PlayerPrefs.SetString(entry.key,entry.text);
                Checkpoint("entry");
            }
            PlayerPrefs.SetString(WorkshopCloudBackupSafety.OwnerKey,intent.user);
            PlayerPrefs.DeleteKey(WorkshopCloudBackupSafety.PendingOwnerKey);
            PlayerPrefs.SetString(RestoredKey,intent.user+":"+intent.digest);
            // A recovered profile must not receive the fresh-install test grant again.
            PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey,1);
            PlayerPrefs.SetString(EligibilityKey,"restored");PlayerPrefs.DeleteKey(BaselineKey);
            PlayerPrefs.Save();Checkpoint("saved");
            File.Delete(PendingPath);RecoveryBlocked=false;
        }
    }
}
