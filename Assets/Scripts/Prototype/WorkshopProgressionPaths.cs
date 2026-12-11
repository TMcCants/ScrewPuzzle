using System;
using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle
{
    public static class WorkshopProgressionPaths
    {
        public const int LegacyCount=36;
        public const string Key="ScrewPuzzle.Progression.Paths.v2";
        [Serializable]private sealed class Data {public int version=2;public List<string> unlocked=new List<string>();}
        private static Data Read(){try{return JsonUtility.FromJson<Data>(PlayerPrefs.GetString(Key,""))??new Data();}catch(ArgumentException){return new Data();}}
        internal static void Ensure()
        {
            var data=Read();if(data.unlocked==null)data.unlocked=new List<string>();bool changed=!PlayerPrefs.HasKey(Key);
            int legacy=Mathf.Clamp(PlayerPrefs.GetInt(WorkshopLevelProgress.UnlockKey,1),1,LegacyCount);
            foreach(var level in WorkshopLevels.All)
            {
                bool eligible=level.Number<=LegacyCount?level.Number<=legacy:
                    level.Id=="seaside-workshop-012" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("seaside-workshop-011"),0)==1 ||
                    level.Id=="seaside-workshop-011" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("seaside-workshop-010"),0)==1 ||
                    level.Id=="seaside-workshop-010" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("seaside-workshop-009"),0)==1 ||
                    level.Id=="seaside-workshop-009" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("seaside-workshop-008"),0)==1 ||
                    level.Id=="seaside-workshop-008" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("seaside-workshop-007"),0)==1 ||
                    level.Id=="seaside-workshop-007" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("seaside-workshop-006"),0)==1 ||
                    level.Id=="music-room-012" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("music-room-011"),0)==1 ||
                    level.Id=="music-room-011" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("music-room-010"),0)==1 ||
                    level.Id=="music-room-010" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("music-room-009"),0)==1 ||
                    level.Id=="music-room-009" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("music-room-008"),0)==1 ||
                    level.Id=="music-room-008" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("music-room-007"),0)==1 ||
                    level.Id=="music-room-007" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("music-room-006"),0)==1 ||
                    level.Id=="retro-diner-007" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("retro-diner-006"),0)==1 ||
                    level.Id=="retro-diner-008" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("retro-diner-007"),0)==1 ||
                    level.Id=="retro-diner-009" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("retro-diner-008"),0)==1 ||
                    level.Id=="retro-diner-010" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("retro-diner-009"),0)==1 ||
                    level.Id=="retro-diner-011" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("retro-diner-010"),0)==1 ||
                    level.Id=="retro-diner-012" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("retro-diner-011"),0)==1 ||
                    level.Id=="vintage-arcade-007" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("vintage-arcade-006"),0)==1 ||
                    level.Id=="vintage-arcade-008" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("vintage-arcade-007"),0)==1 ||
                    level.Id=="vintage-arcade-009" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("vintage-arcade-008"),0)==1 ||
                    level.Id=="vintage-arcade-010" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("vintage-arcade-009"),0)==1 ||
                    level.Id=="vintage-arcade-011" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("vintage-arcade-010"),0)==1 ||
                    level.Id=="vintage-arcade-012" && PlayerPrefs.GetInt(WorkshopLevelProgress.CompletionKey("vintage-arcade-011"),0)==1;
                if(eligible && !data.unlocked.Contains(level.Id)){data.unlocked.Add(level.Id);changed=true;}
            }
            if(changed){PlayerPrefs.SetString(Key,JsonUtility.ToJson(data));PlayerPrefs.Save();}
        }
        internal static bool Contains(string id)=>Read().unlocked?.Contains(id)==true;
        public static bool IsDinerExpansion(WorkshopLevel level)=>level.Id=="retro-diner-007" || level.Id=="retro-diner-008" || level.Id=="retro-diner-009" || level.Id=="retro-diner-010" || level.Id=="retro-diner-011" || level.Id=="retro-diner-012";
        public static bool HasNewDinerBoard=>(WorkshopLevelProgress.IsUnlocked("retro-diner-007") && !WorkshopLevelProgress.IsCompleted("retro-diner-007")) || (WorkshopLevelProgress.IsUnlocked("retro-diner-008") && !WorkshopLevelProgress.IsCompleted("retro-diner-008")) || (WorkshopLevelProgress.IsUnlocked("retro-diner-009") && !WorkshopLevelProgress.IsCompleted("retro-diner-009")) || (WorkshopLevelProgress.IsUnlocked("retro-diner-010") && !WorkshopLevelProgress.IsCompleted("retro-diner-010")) || (WorkshopLevelProgress.IsUnlocked("retro-diner-011") && !WorkshopLevelProgress.IsCompleted("retro-diner-011")) || (WorkshopLevelProgress.IsUnlocked("retro-diner-012") && !WorkshopLevelProgress.IsCompleted("retro-diner-012"));
        public static bool HasNewArcadeBoard=>(WorkshopLevelProgress.IsUnlocked("vintage-arcade-007") && !WorkshopLevelProgress.IsCompleted("vintage-arcade-007")) || (WorkshopLevelProgress.IsUnlocked("vintage-arcade-008") && !WorkshopLevelProgress.IsCompleted("vintage-arcade-008")) || (WorkshopLevelProgress.IsUnlocked("vintage-arcade-009") && !WorkshopLevelProgress.IsCompleted("vintage-arcade-009")) || (WorkshopLevelProgress.IsUnlocked("vintage-arcade-010") && !WorkshopLevelProgress.IsCompleted("vintage-arcade-010")) || (WorkshopLevelProgress.IsUnlocked("vintage-arcade-011") && !WorkshopLevelProgress.IsCompleted("vintage-arcade-011")) || (WorkshopLevelProgress.IsUnlocked("vintage-arcade-012") && !WorkshopLevelProgress.IsCompleted("vintage-arcade-012"));
        public static bool HasNewMusicBoard=>(WorkshopLevelProgress.IsUnlocked("music-room-012") && !WorkshopLevelProgress.IsCompleted("music-room-012")) || (WorkshopLevelProgress.IsUnlocked("music-room-011") && !WorkshopLevelProgress.IsCompleted("music-room-011")) || (WorkshopLevelProgress.IsUnlocked("music-room-010") && !WorkshopLevelProgress.IsCompleted("music-room-010")) || (WorkshopLevelProgress.IsUnlocked("music-room-009") && !WorkshopLevelProgress.IsCompleted("music-room-009")) || (WorkshopLevelProgress.IsUnlocked("music-room-008") && !WorkshopLevelProgress.IsCompleted("music-room-008")) || WorkshopLevelProgress.IsUnlocked("music-room-007") && !WorkshopLevelProgress.IsCompleted("music-room-007");
        public static bool HasNewSeasideBoard=>(WorkshopLevelProgress.IsUnlocked("seaside-workshop-012") && !WorkshopLevelProgress.IsCompleted("seaside-workshop-012")) || (WorkshopLevelProgress.IsUnlocked("seaside-workshop-011") && !WorkshopLevelProgress.IsCompleted("seaside-workshop-011")) || (WorkshopLevelProgress.IsUnlocked("seaside-workshop-010") && !WorkshopLevelProgress.IsCompleted("seaside-workshop-010")) || (WorkshopLevelProgress.IsUnlocked("seaside-workshop-009") && !WorkshopLevelProgress.IsCompleted("seaside-workshop-009")) || (WorkshopLevelProgress.IsUnlocked("seaside-workshop-008") && !WorkshopLevelProgress.IsCompleted("seaside-workshop-008")) || WorkshopLevelProgress.IsUnlocked("seaside-workshop-007") && !WorkshopLevelProgress.IsCompleted("seaside-workshop-007");
        public static string Label(WorkshopLevel level)=>level.Id=="seaside-workshop-012"?"SEASIDE BOARD 12":level.Id=="seaside-workshop-011"?"SEASIDE BOARD 11":level.Id=="seaside-workshop-010"?"SEASIDE BOARD 10":level.Id=="seaside-workshop-009"?"SEASIDE BOARD 9":level.Id=="seaside-workshop-008"?"SEASIDE BOARD 8":level.Id=="seaside-workshop-007"?"SEASIDE BOARD 7":level.Id=="music-room-012"?"MUSIC BOARD 12":level.Id=="music-room-011"?"MUSIC BOARD 11":level.Id=="music-room-010"?"MUSIC BOARD 10":level.Id=="music-room-009"?"MUSIC BOARD 9":level.Id=="music-room-008"?"MUSIC BOARD 8":level.Id=="music-room-007"?"MUSIC BOARD 7":level.Id=="retro-diner-007"?"DINER BOARD 7":level.Id=="retro-diner-008"?"DINER BOARD 8":level.Id=="retro-diner-009"?"DINER BOARD 9":level.Id=="retro-diner-010"?"DINER BOARD 10":level.Id=="retro-diner-011"?"DINER BOARD 11":level.Id=="retro-diner-012"?"DINER BOARD 12":level.Id=="vintage-arcade-007"?"ARCADE BOARD 7":level.Id=="vintage-arcade-008"?"ARCADE BOARD 8":level.Id=="vintage-arcade-009"?"ARCADE BOARD 9":level.Id=="vintage-arcade-010"?"ARCADE BOARD 10":level.Id=="vintage-arcade-011"?"ARCADE BOARD 11":level.Id=="vintage-arcade-012"?"ARCADE BOARD 12":"LEVEL "+level.Number;
    }
}
