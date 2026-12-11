using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;
namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopTestCoinsTests:WorkshopRunTestIsolation
    {
        private bool had;private int marker;
        [SetUp]public void RememberMarker(){had=PlayerPrefs.HasKey(WorkshopTestCoins.InitialGrantKey);marker=PlayerPrefs.GetInt(WorkshopTestCoins.InitialGrantKey);PlayerPrefs.DeleteKey(WorkshopTestCoins.InitialGrantKey);}
        private static void Wallet(int coins){PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":"+coins+",\"bonusPolicy\":1}");}
        [Test]public void OrdinaryPhoneBuildDoesNotGrantTestCurrency(){var settings=Resources.Load<TextAsset>("WorkshopPlaytest");Assert.That(settings,Is.Not.Null);Assert.That(WorkshopTestCoins.IsEnabled(false,false,settings.text),Is.False);Assert.That(WorkshopTestCoins.IsEnabled(false,false,null),Is.False);}
        [Test]public void RefillProvidesTenThousandWithoutReducingLargerBalances(){Wallet(17);Assert.That(WorkshopTestCoins.Refill(),Is.EqualTo(10000));Assert.That(WorkshopEconomy.SpendCoins(1450,"test-bonus-bundle"),Is.True);Assert.That(WorkshopEconomy.Coins,Is.EqualTo(8550));Assert.That(WorkshopTestCoins.Refill(),Is.EqualTo(10000));Wallet(12000);Assert.That(WorkshopTestCoins.Refill(),Is.EqualTo(12000));}
        [Test]public void PriorBuildGrantDoesNotSuppressNewTestRefill(){bool had=PlayerPrefs.HasKey("ScrewPuzzle.Testing.InitialCoins.v1");int old=PlayerPrefs.GetInt("ScrewPuzzle.Testing.InitialCoins.v1");try{PlayerPrefs.SetInt("ScrewPuzzle.Testing.InitialCoins.v1",1);Wallet(12);WorkshopTestCoins.EnsureInitialGrant();Assert.That(WorkshopEconomy.Coins,Is.EqualTo(10000));WorkshopEconomy.SpendCoins(150,"lighthouse-refill-check");WorkshopTestCoins.EnsureInitialGrant();Assert.That(WorkshopEconomy.Coins,Is.EqualTo(9850));}finally{if(had)PlayerPrefs.SetInt("ScrewPuzzle.Testing.InitialCoins.v1",old);else PlayerPrefs.DeleteKey("ScrewPuzzle.Testing.InitialCoins.v1");}}
        [Test]public void InitialGrantIsOnceWhileManualRefillRemainsAvailable(){Wallet(0);WorkshopTestCoins.EnsureInitialGrant();Assert.That(WorkshopEconomy.Coins,Is.EqualTo(10000));WorkshopEconomy.SpendCoins(150,"drill-test");WorkshopTestCoins.EnsureInitialGrant();Assert.That(WorkshopEconomy.Coins,Is.EqualTo(9850));Assert.That(WorkshopTestCoins.Refill(),Is.EqualTo(10000));}
        [Test]public void RewardsAndBonusPricesStayUnchanged(){Wallet(0);Assert.That(WorkshopEconomy.RewardWin("toy-shop-002","first"),Is.EqualTo(15));Assert.That(WorkshopEconomy.RewardWin("toy-shop-002","replay"),Is.EqualTo(3));Assert.That(WorkshopEconomy.BroomPrice,Is.EqualTo(200));Assert.That(WorkshopEconomy.MagnetPrice,Is.EqualTo(250));Assert.That(WorkshopEconomy.DrillPrice,Is.EqualTo(150));Assert.That(WorkshopEconomy.TrayPrice(0),Is.EqualTo(150));Assert.That(WorkshopEconomy.TrayPrice(1),Is.EqualTo(250));}
        [Test]public void ManualRefillAddsThreeOfEachToolWithoutReducingLargerStock()
        {
            Wallet(0);WorkshopEconomy.GrantTools(WorkshopBooster.Magnet,8,"refill-test-owned");WorkshopTestCoins.Refill();
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(3));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(3));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Magnet),Is.EqualTo(8));
        }
        [UnityTest]public IEnumerator SettingsHasRemoveAdsInsteadOfRefillAndPreservesRun(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return UiFlow();yield return new ExitPlayMode();}
        private static IEnumerator UiFlow()
        {
            Wallet(0);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);string id=WorkshopLevels.All[0].Id;WorkshopRunSave.Clear(id);ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;Time.timeScale=12;var p=Object.FindFirstObjectByType<Radio3DPuzzle>();var head=Object.FindObjectsByType<Radio3DScrew>(FindObjectsSortMode.None).First(s=>s.IsAccessible && p.HasMatchingTray(s.ColorId));Assert.That(p.TryAdd(head),Is.True);yield return WorkshopPinballPlanningTests.Settle(p);string attempt=p.AttemptId;
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;var home=Object.FindFirstObjectByType<WorkshopHomeBootstrap>();float end=Time.realtimeSinceStartup+15;while(home.IsStartupVisible && Time.realtimeSinceStartup<end)yield return null;Assert.That(home.IsStartupVisible,Is.False);home.ShowSettings();yield return null;Canvas.ForceUpdateCanvases();Assert.That(GameObject.Find("Refill Test Coins"),Is.Null);Assert.That(GameObject.Find("Test Coins Note"),Is.Null);Assert.That(GameObject.Find("Settings Remove Ads"),Is.Null);Assert.That(WorkshopEconomy.Coins,Is.Zero);
            home.ShowStore();yield return null;Canvas.ForceUpdateCanvases();
            foreach(string name in new[]{"Buy Bonus Bundle","Buy BROOMS","Buy MAGNETS","Buy DRILLS","Buy Remove Ads"})Assert.That(GameObject.Find(name).GetComponent<Button>().interactable,Is.False);
            Assert.That(GameObject.Find("Tool Pack Card 2"),Is.Not.Null);CheckSeparated("Store Restore","Store Retry");CheckSeparated("Store Retry","Store Home");CaptureSettings();
            ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;p=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(p.RemovedCount,Is.EqualTo(1));Assert.That(p.AttemptId,Is.EqualTo(attempt));Assert.That(WorkshopEconomy.Coins,Is.Zero);
        }
        private static void CaptureSettings()
        {
            var canvas=Object.FindFirstObjectByType<Canvas>();var view=Object.FindFirstObjectByType<Camera>();
            var mode=canvas.renderMode;var camera=canvas.worldCamera;float distance=canvas.planeDistance;var previous=RenderTexture.active;
            var target=new RenderTexture(Screen.width,Screen.height,24);var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            try{canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=view;canvas.planeDistance=.5f;view.targetTexture=target;Canvas.ForceUpdateCanvases();view.Render();RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();System.IO.File.WriteAllBytes("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/UnifiedStore.png",texture.EncodeToPNG());}
            finally{view.targetTexture=null;RenderTexture.active=previous;canvas.renderMode=mode;canvas.worldCamera=camera;canvas.planeDistance=distance;Object.Destroy(texture);target.Release();Object.Destroy(target);}
        }
        private static void CheckSeparated(string upper,string lower)
        {
            var a=GameObject.Find(upper).GetComponent<RectTransform>();var b=GameObject.Find(lower).GetComponent<RectTransform>();
            Assert.That(a.anchoredPosition.y-a.rect.height*.5f,Is.GreaterThan(b.anchoredPosition.y+b.rect.height*.5f),upper+" overlaps "+lower);
        }
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();if(had)PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey,marker);else PlayerPrefs.DeleteKey(WorkshopTestCoins.InitialGrantKey);WorkshopPolishTests.RestoreGameView();}
    }
}
