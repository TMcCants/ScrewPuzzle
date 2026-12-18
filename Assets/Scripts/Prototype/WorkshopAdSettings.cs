using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ScrewPuzzle
{
    [Serializable]
    public sealed class WorkshopAdSettings
    {
        public bool testAdsEnabled, liveAdsEnabled;
        public string intendedAudience, androidRewardedUnit, iosRewardedUnit, androidInterstitialUnit, iosInterstitialUnit;
        public bool ValidLiveUnits => ValidUnit(androidRewardedUnit) && ValidUnit(iosRewardedUnit)
            && ValidUnit(androidInterstitialUnit) && ValidUnit(iosInterstitialUnit);
        public static bool ValidUnit(string value) => value != null
            && Regex.IsMatch(value, @"^ca-app-pub-7868682448757938/\d{10}$");
        public static WorkshopAdSettings Read()
        {
            try { return JsonUtility.FromJson<WorkshopAdSettings>(Resources.Load<TextAsset>("WorkshopAds")?.text ?? "{}") ?? new WorkshopAdSettings(); }
            catch (ArgumentException) { return new WorkshopAdSettings(); }
        }
        public bool Enabled => testAdsEnabled != liveAdsEnabled && (!liveAdsEnabled || ValidLiveUnits);
        // Editor previews always use Google's sample units, never monetized inventory.
        public bool UsesLiveInventory => liveAdsEnabled && !testAdsEnabled && !Application.isEditor;
    }
}
