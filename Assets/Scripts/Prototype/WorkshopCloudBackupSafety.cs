using System;
using System.IO;
using UnityEngine;

namespace ScrewPuzzle
{
    public static class WorkshopCloudBackupSafety
    {
        public const string OwnerKey="ScrewPuzzle.Cloud.LocalOwner.v1";
        public const string PendingOwnerKey="ScrewPuzzle.Cloud.PendingOwner.v1";
        public static string Owner=>PlayerPrefs.GetString(OwnerKey,"");
        public static string EffectiveOwner=>string.IsNullOrEmpty(Owner)?PlayerPrefs.GetString(PendingOwnerKey,""):Owner;
        public static void Reserve(string userId)
        {
            if(string.IsNullOrEmpty(userId) || !string.IsNullOrEmpty(EffectiveOwner) && EffectiveOwner!=userId)throw new IOException("Different local account.");
            if(string.IsNullOrEmpty(Owner)){PlayerPrefs.SetString(PendingOwnerKey,userId);PlayerPrefs.Save();}
        }
        public static void Bind(string userId){Reserve(userId);PlayerPrefs.SetString(OwnerKey,userId);PlayerPrefs.DeleteKey(PendingOwnerKey);PlayerPrefs.Save();}
        public static void Protect(string payload)
        {
            string directory=Path.Combine(Application.persistentDataPath,"CloudBackupSafety");Directory.CreateDirectory(directory);
            string path=Path.Combine(directory,"initial-"+WorkshopInitialCloudBackup.Digest(payload)+".json");
            if(File.Exists(path)){if(File.ReadAllText(path)!=payload)throw new IOException("Safety snapshot mismatch.");return;}
            string temporary=Path.Combine(directory,Guid.NewGuid().ToString("N")+".tmp");
            try{File.WriteAllText(temporary,payload);File.Move(temporary,path);}
            finally{if(File.Exists(temporary))File.Delete(temporary);}
        }
    }
}
