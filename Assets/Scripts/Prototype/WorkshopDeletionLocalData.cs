using System;
using System.IO;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class WorkshopDeletionJournal:IWorkshopDeletionJournal
    {
        public const string Key="ScrewPuzzle.AccountDeletion.Pending.v1";
#if UNITY_EDITOR
        internal static string TestRoot;
#endif
        private static string DirectoryPath
        {
            get
            {
                string root=Application.persistentDataPath;
#if UNITY_EDITOR
                if(TestRoot!=null)root=TestRoot;
#endif
                return Path.Combine(root,"AccountDeletion");
            }
        }
        private static string AcceptedPath=>Path.Combine(DirectoryPath,"accepted.json");
        private static void CheckJournalLinks()
        {
            if(Directory.Exists(DirectoryPath) && (File.GetAttributes(DirectoryPath)&FileAttributes.ReparsePoint)!=0)throw new IOException("Linked deletion directory.");
            if(File.Exists(AcceptedPath) && (File.GetAttributes(AcceptedPath)&FileAttributes.ReparsePoint)!=0)throw new IOException("Linked deletion receipt.");
        }
        public WorkshopDeletionIntent Read()
        {
            CheckJournalLinks();
            // A verified receipt outside PlayerPrefs survives clearing every old save key.
            if(File.Exists(AcceptedPath))
            {var accepted=Parse(File.ReadAllText(AcceptedPath));if(accepted.phase!=2)throw new IOException("Invalid accepted receipt.");return accepted;}
            if(!PlayerPrefs.HasKey(Key))return null;
            return Parse(PlayerPrefs.GetString(Key));
        }
        private static WorkshopDeletionIntent Parse(string json)
        {
            WorkshopDeletionIntent value;
            try{value=JsonUtility.FromJson<WorkshopDeletionIntent>(json);}
            catch(ArgumentException error){throw new IOException("Invalid deletion intent.",error);}
            if(value==null || value.version!=1 || string.IsNullOrEmpty(value.userId) || value.phase<0 || value.phase>2)throw new IOException("Invalid deletion intent.");return value;
        }
        public void Write(WorkshopDeletionIntent intent)
        {
            CheckJournalLinks();
            string json=JsonUtility.ToJson(intent);Parse(json);
            if(intent.phase==2)
            {
                Directory.CreateDirectory(DirectoryPath);
                if(File.Exists(AcceptedPath)){var previous=Read();if(previous.userId!=intent.userId)throw new IOException("Different accepted request.");}
                else
                {
                    string temporary=Path.Combine(DirectoryPath,"accepted-"+Guid.NewGuid().ToString("N")+".tmp");
                    try{File.WriteAllText(temporary,json);File.Move(temporary,AcceptedPath);}finally{if(File.Exists(temporary))File.Delete(temporary);}
                }
            }
            PlayerPrefs.SetString(Key,json);PlayerPrefs.Save();
        }
        public void Clear()
        {
            CheckJournalLinks();
            PlayerPrefs.DeleteKey(Key);PlayerPrefs.Save();
            if(!Directory.Exists(DirectoryPath))return;
            foreach(string temporary in Directory.GetFiles(DirectoryPath,"accepted-*.tmp"))File.Delete(temporary);
            // Remove the accepted receipt last so failed cleanup can still resume.
            if(File.Exists(AcceptedPath))File.Delete(AcceptedPath);
            if(Directory.GetFileSystemEntries(DirectoryPath).Length==0)Directory.Delete(DirectoryPath);
        }
        internal static bool Exists=>PlayerPrefs.HasKey(Key) || File.Exists(AcceptedPath);
    }
    public static class WorkshopDeletionLocalData
    {
#if UNITY_EDITOR
        internal static string TestRoot;
#endif
        public static void Clear(string uid)
        {
            string owner=WorkshopCloudBackupSafety.EffectiveOwner;
            if(!string.IsNullOrEmpty(owner) && owner!=uid)throw new IOException("Different profile owner.");
            var accepted=new WorkshopDeletionJournal().Read();
            if(accepted==null || accepted.userId!=uid || accepted.phase!=2)throw new IOException("Deletion request not verified.");
            string root=Application.persistentDataPath;
#if UNITY_EDITOR
            if(TestRoot!=null)root=TestRoot;
#endif
            root=Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar)+Path.DirectorySeparatorChar;
            foreach(string name in new[]{"AccountSafetyBackup","CloudBackupSafety","CloudRestore"})
            {
                string path=Path.GetFullPath(Path.Combine(root,name));
                if(!path.StartsWith(root,StringComparison.OrdinalIgnoreCase) || path==root.TrimEnd(Path.DirectorySeparatorChar))throw new IOException("Invalid cleanup path.");
                if(!Directory.Exists(path))continue;
                // Never traverse links outside the app's own safety directories.
                CheckLinks(path);Directory.Delete(path,true);
            }
            // This app has one local gameplay profile. Clear all app preferences,
            // including historical/dynamic run backups that a key allowlist cannot enumerate.
            // The accepted receipt is safely outside PlayerPrefs until sign-out finishes.
            PlayerPrefs.DeleteAll();PlayerPrefs.Save();
        }
        private static void CheckLinks(string path)
        {
            if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException("Linked safety directory.");
            foreach(string entry in Directory.GetFileSystemEntries(path))
            {if((File.GetAttributes(entry)&FileAttributes.ReparsePoint)!=0)throw new IOException("Linked safety file.");if(Directory.Exists(entry))CheckLinks(entry);}
        }
    }
}
