using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ScrewPuzzle.Editor
{
    [InitializeOnLoad]
    public static class WorkshopPlaytestCoinsMenu
    {
        private static string LogDirectory=>Path.GetFullPath(Path.Combine(Application.dataPath,"../Logs"));
        static WorkshopPlaytestCoinsMenu()
        {
            EditorApplication.delayCall+=ApplyPendingRequest;
            EditorApplication.playModeStateChanged+=state=>
            {if(state==PlayModeStateChange.EnteredPlayMode)EditorApplication.delayCall+=ApplyPendingRequest;};
        }

        [MenuItem("Tools/ScrewPuzzle/Testing/Refill Test Coins")]
        public static void Refill()
        {
            int before=WorkshopEconomy.Coins;
            int after=WorkshopEconomy.RefillPlaytestCoins();
            Directory.CreateDirectory(LogDirectory);
            File.WriteAllText(Path.Combine(LogDirectory,"TestCoinRefillReceipt.json"),
                JsonUtility.ToJson(new Receipt{before=before,after=after,utc=DateTime.UtcNow.ToString("O")},true));
            Debug.Log("Playtest wallet refilled: "+after+" coins. Current puzzle and progress preserved.");
        }

        private static void ApplyPendingRequest()
        {
            string request=Path.Combine(LogDirectory,"RefillTestCoins.request");
            if(EditorApplication.isCompiling || EditorApplication.isUpdating)
            {EditorApplication.delayCall+=ApplyPendingRequest;return;}
            bool requested=File.Exists(request);
            var asset=Resources.Load<TextAsset>("WorkshopPlaytest");
            var settings=asset==null?null:JsonUtility.FromJson<Settings>(asset.text);
            bool automatic=!Application.isBatchMode && settings!=null && settings.testCoinsEnabled && settings.editorCoinRefill;
            if(requested || automatic && WorkshopEconomy.Coins<10000)Refill();
            if(requested)File.Delete(request);
        }
        [Serializable]private sealed class Settings{public bool testCoinsEnabled,editorCoinRefill;}
        [Serializable]private sealed class Receipt{public int before,after;public string utc;}
    }
}
