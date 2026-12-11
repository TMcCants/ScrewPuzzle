using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ScrewPuzzle
{
    // A local safety copy only. Capturing must never migrate or modify the player's save.
    public static class WorkshopLocalSaveBackup
    {
        [Serializable] public sealed class Entry { public string key, text; public int number; public bool isInteger; }
        [Serializable] public sealed class Snapshot { public int version=1; public string createdUtc; public List<Entry> entries=new List<Entry>(); }
        public static Dictionary<string,bool> KnownKeys()
        {
            var strings=new HashSet<string> { WorkshopEconomy.Key,WorkshopEconomy.LegacyBackupKey,WorkshopEconomy.InventoryBackupKey,
                WorkshopLives.Key,WorkshopPlayerProfile.NameKey,WorkshopPlayerProfile.LastBoardKey,WorkshopProfileIcons.SelectionKey,
                WorkshopProfileFrames.SelectionKey,WorkshopProgressionPaths.Key,WorkshopLevels.SelectedKey,WorkshopCarReplay.SelectionKey,WorkshopBonusShop.Key };
            var integers=new HashSet<string> { WorkshopLevelProgress.MigrationKey,WorkshopLevelProgress.UnlockKey,WorkshopLevelProgress.UniqueToysKey,
                WorkshopMusic.PreferenceKey,WorkshopTutorial.PreferenceKey,"SoundEnabled","ScrewPuzzle.Testing.InitialCoins.v2",
                "ScrewPuzzle.WorkshopRobot84.Palette.v1","ScrewPuzzle.Whac150.Palette.v1" };
            var levels=new List<WorkshopLevel>(WorkshopLevels.All);levels.Add(WorkshopExperiments.Challenge);
            foreach(var level in levels)
            {
                integers.Add("ScrewPuzzle.Level.Completed.v1."+level.Id);
                integers.Add("ScrewPuzzle.Workshop3D.Completed.v1."+level.BoardId);
                integers.Add("ScrewPuzzle.ReplayVariant.v1."+level.Id);
                integers.Add("ScrewPuzzle.ReplayVariant.v1."+level.BoardId);
                strings.Add("ScrewPuzzle.Level.Run.v1."+level.Id);
                strings.Add("ScrewPuzzle.Workshop3D.Run.v1."+level.BoardId);
                strings.Add("ScrewPuzzle.BonusAttempt.v1."+level.Id);
                strings.Add("ScrewPuzzle.BonusPurchase.v1."+level.Id);
            }
            var keys=strings.ToDictionary(k=>k,k=>false);foreach(string key in integers)keys[key]=true;return keys;
        }
        public static Snapshot Capture()
        {
            var snapshot=new Snapshot { createdUtc=DateTime.UtcNow.ToString("O") };
            foreach(var item in KnownKeys().OrderBy(k=>k.Key))if(PlayerPrefs.HasKey(item.Key))
                snapshot.entries.Add(item.Value?new Entry {key=item.Key,isInteger=true,number=PlayerPrefs.GetInt(item.Key)}:new Entry {key=item.Key,text=PlayerPrefs.GetString(item.Key)});
            return snapshot;
        }
        public static string CreateOnce(string directory=null)
        {
            directory=directory??Path.Combine(Application.persistentDataPath,"AccountSafetyBackup");
            Directory.CreateDirectory(directory);
            string path=Path.Combine(directory,"before-google-sign-in-v1.json");
            if(File.Exists(path))
            {
                Snapshot previous;
                try {previous=JsonUtility.FromJson<Snapshot>(File.ReadAllText(path));}
                catch(ArgumentException){throw new IOException("Invalid local safety copy.");}
                if(previous==null || previous.version!=1 || previous.entries==null)throw new IOException("Invalid local safety copy.");
                return path;
            }
            string temp=Path.Combine(directory,Guid.NewGuid().ToString("N")+".tmp");
            try { File.WriteAllText(temp,JsonUtility.ToJson(Capture()));File.Move(temp,path); }
            finally { if(File.Exists(temp))File.Delete(temp); }
            return path;
        }
    }
}
