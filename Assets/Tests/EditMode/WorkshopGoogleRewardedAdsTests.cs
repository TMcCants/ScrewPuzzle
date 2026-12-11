using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopGoogleRewardedAdsTests : WorkshopRunTestIsolation
    {
        [UnityTest]public IEnumerator OfficialSdkPlaceholder_CancelThenEarn_TrayAndAudioRecover()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);
            yield return new EnterPlayMode();
            LevelTestPreferences.Fresh();PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,36);
            PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey,1);
            PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":0,\"bonusPolicy\":2}");
            ThreeDBoardNavigation.OpenLevel("toy-shop-002");yield return null;yield return null;
            var p=Object.FindFirstObjectByType<Radio3DPuzzle>();
            var provider=new GameObject("SDK integration test").AddComponent<WorkshopGoogleRewardedAds>();
            Object.DontDestroyOnLoad(provider.gameObject);
            WorkshopRewardedAds.Provider=provider;
            typeof(WorkshopGoogleRewardedAds).GetMethod("Initialize",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(provider,null);
            yield return Ready(provider);
            var hud=Object.FindFirstObjectByType<WorkshopBoosterHud>();hud.OpenTray(2);yield return null;
            Time.timeScale=2;AudioListener.pause=false;
            GameObject.Find("Watch Bonus Ad").GetComponent<Button>().onClick.Invoke();yield return null;
            Assert.That(Time.timeScale,Is.Zero);Assert.That(AudioListener.pause,Is.True);Assert.That(provider.IsAvailable,Is.False);
            var canvas=MockCanvas();Assert.That(canvas.sortingOrder,Is.EqualTo(32760));
            canvas.GetComponentsInChildren<Button>(true)[1].onClick.Invoke();yield return null;yield return null;
            Assert.That(p.BonusTraysOpen,Is.Zero);Assert.That(WorkshopEconomy.Coins,Is.Zero);
            Assert.That(Time.timeScale,Is.EqualTo(2));Assert.That(AudioListener.pause,Is.False);
            yield return Ready(provider);GameObject.Find("Watch Bonus Ad").GetComponent<Button>().onClick.Invoke();
            float end=Time.realtimeSinceStartup+25;
            while(p.BonusTraysOpen==0 && Time.realtimeSinceStartup<end)yield return null;
            Assert.That(p.BonusTraysOpen,Is.EqualTo(1));Assert.That(p.Trays[2].IsOpen,Is.True);
            Assert.That(WorkshopEconomy.Coins,Is.Zero);Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            MockCanvas().GetComponentsInChildren<Button>(true)[1].onClick.Invoke();yield return null;yield return null;
            Assert.That(Time.timeScale,Is.EqualTo(2));Assert.That(AudioListener.pause,Is.False);
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;
            ThreeDBoardNavigation.OpenLevel("toy-shop-002");yield return null;yield return null;
            Assert.That(Object.FindFirstObjectByType<Radio3DPuzzle>().BonusTraysOpen,Is.EqualTo(1));
            // A previous rewarded ad must not prevent another earned reward on the next board.
            ThreeDBoardNavigation.OpenLevel("toy-shop-003");yield return null;yield return null;
            p=Object.FindFirstObjectByType<Radio3DPuzzle>();yield return Ready(provider);
            Object.FindFirstObjectByType<WorkshopBoosterHud>().OpenTray(2);yield return null;
            Assert.That(GameObject.Find("Watch Bonus Ad").GetComponent<Button>().interactable,Is.True);
            GameObject.Find("Watch Bonus Ad").GetComponent<Button>().onClick.Invoke();
            end=Time.realtimeSinceStartup+25;while(p.BonusTraysOpen==0 && Time.realtimeSinceStartup<end)yield return null;
            Assert.That(p.BonusTraysOpen,Is.EqualTo(1),"Second board must accept another deliberately rewarded ad");
            MockCanvas().GetComponentsInChildren<Button>(true)[1].onClick.Invoke();yield return null;yield return null;
            Assert.That(Time.timeScale,Is.EqualTo(2));Assert.That(AudioListener.pause,Is.False);yield return Ready(provider);
            Object.Destroy(provider.gameObject);yield return null;yield return new ExitPlayMode();
        }
        static Canvas MockCanvas()=>Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Single(c=>c.name=="768x1024(Clone)" || c.name=="1024x768(Clone)");
        static IEnumerator Ready(WorkshopGoogleRewardedAds provider)
        {float end=Time.realtimeSinceStartup+20;while(!provider.IsAvailable && Time.realtimeSinceStartup<end)yield return null;Assert.That(provider.IsAvailable,Is.True);}
        [UnityTearDown]public IEnumerator Cleanup()
        {
            var provider=Object.FindFirstObjectByType<WorkshopGoogleRewardedAds>();if(provider!=null)Object.DestroyImmediate(provider.gameObject);
            WorkshopRewardedAds.Provider=null;AudioListener.pause=false;Time.timeScale=1;
            if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();
        }
    }
}
