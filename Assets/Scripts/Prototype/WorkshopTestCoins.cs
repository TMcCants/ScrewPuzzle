using System;
using UnityEngine;
namespace ScrewPuzzle
{
    // Internal playtest builds only. Normal rewards and bonus prices are unchanged.
    internal static class WorkshopTestCoins
    {
        internal const int Balance=10000;
        internal const string InitialGrantKey="ScrewPuzzle.Testing.InitialCoins.v2";
        [Serializable]private sealed class Settings{public bool testCoinsEnabled;}
        internal static bool Enabled=>IsEnabled(Application.isEditor,Debug.isDebugBuild,Resources.Load<TextAsset>("WorkshopPlaytest")?.text);
        internal static bool IsEnabled(bool editor,bool development,string settings)
        {
            if(editor || development)return true;
            return !string.IsNullOrEmpty(settings) && JsonUtility.FromJson<Settings>(settings)?.testCoinsEnabled==true;
        }
        internal static void EnsureInitialGrant()
        {
            if(!Enabled)return;
            if(PlayerPrefs.GetInt(InitialGrantKey,0)==1)return;
            Refill();PlayerPrefs.SetInt(InitialGrantKey,1);PlayerPrefs.Save();
        }
        internal static int Refill()
        {if(!Enabled)return WorkshopEconomy.Coins;WorkshopEconomy.RefillTestTools();return WorkshopEconomy.RefillTestWallet();}
    }
}
