using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopBonusShopUiTests : WorkshopRunTestIsolation
    {
        [UnityTest]public IEnumerator Phone_TestShopAndOwnedTools(){Begin(540,960);yield return new EnterPlayMode();yield return Review(540,960);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator Tablet_TestShopAndOwnedTools(){Begin(1280,800);yield return new EnterPlayMode();yield return Review(1280,800);yield return new ExitPlayMode();}
        private static void Begin(int width,int height)
        {
            PlayerPrefs.DeleteKey(WorkshopBonusShop.Key);PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":77,\"brooms\":3,\"magnets\":4,\"drills\":5,\"bonusPolicy\":2}");
            PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey,1);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);
            WorkshopPolishTests.SetGameView(width,height);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);
        }
        private static IEnumerator Review(int width,int height)
        {
            PlayerPrefs.DeleteKey(WorkshopBonusShop.Key);PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":77,\"brooms\":3,\"magnets\":4,\"drills\":5,\"bonusPolicy\":2}");
            WorkshopPolishTests.SetGameView(width,height);yield return null;yield return null;
            var home=Object.FindFirstObjectByType<WorkshopHomeBootstrap>();float end=Time.realtimeSinceStartup+10;
            while(home.IsStartupVisible && Time.realtimeSinceStartup<end)yield return null;
            Assert.That(home.IsStartupVisible,Is.False);
            Assert.That(Resources.Load<TextAsset>("WorkshopShop"),Is.Not.Null,"Shop configuration imported");
            Assert.That(WorkshopBonusShop.Enabled,Is.True,"Internal test shop enabled");
            Assert.That(GameObject.Find("Home Play"),Is.Not.Null,"Home page ready");
            Click("Open Bonus Shop");yield return null;Fit();
            Assert.That(GameObject.Find("Bundle Price").GetComponent<Text>().text,Is.EqualTo("$5.99 USD"));
            Assert.That(GameObject.Find("Broom Bundle Count").GetComponent<Text>().text,Is.EqualTo("5 BROOMS"));
            Capture("BonusShop-"+width+"x"+height);
            Click("Test Bundle Purchase");yield return null;Fit();
            Assert.That(GameObject.Find("Page Subtitle").GetComponent<Text>().text,Does.Contain("NOTHING WILL BE CHARGED"));
            Capture("BonusCheckout-"+width+"x"+height);
            Click("Cancel Test Purchase");yield return null;Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(3));
            Click("Test Bundle Purchase");yield return null;Click("Fail Test Purchase");yield return null;
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Magnet),Is.EqualTo(4));
            Click("Test Bundle Purchase");yield return null;var complete=GameObject.Find("Complete Test Purchase").GetComponent<Button>();
            Click("Complete Test Purchase");complete.onClick.Invoke();yield return null;
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(8));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Magnet),Is.EqualTo(9));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(10));
            Assert.That(GameObject.Find("Bundle Message").GetComponent<Text>().text,Does.Contain("COMPLETE"));
            Click("Test Bundle Purchase");yield return null;string pending=WorkshopBonusShop.Current.id;Click("Leave Test Checkout");yield return null;
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;Click("Open Bonus Shop");yield return null;
            Assert.That(WorkshopBonusShop.Current.id,Is.EqualTo(pending));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(10));
            Click("Test Bundle Purchase");yield return null;Click("Cancel Test Purchase");yield return null;
            ThreeDBoardNavigation.OpenLevel("toy-shop-002");yield return null;yield return null;
            var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();string attempt=puzzle.AttemptId;
            Click("Drill Booster");yield return null;Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(6));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(9));
            puzzle.Restart();yield return null;Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(5));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(9));
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(8));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(77));
        }
        static void Fit()
        {
            Canvas.ForceUpdateCanvases();foreach(var text in GameObject.Find("Home Layout").GetComponentsInChildren<Text>())
                Assert.That(text.preferredHeight,Is.LessThanOrEqualTo(text.rectTransform.rect.height+2),text.name+" text fits");
        }
        static void Capture(string name)
        {
            const string output="C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/BonusPackage/";System.IO.Directory.CreateDirectory(output);
            var canvas=Object.FindFirstObjectByType<Canvas>();var camera=Object.FindFirstObjectByType<Camera>();
            var previous=RenderTexture.active;var mode=canvas.renderMode;var oldCamera=canvas.worldCamera;float distance=canvas.planeDistance;
            var target=new RenderTexture(Screen.width,Screen.height,24);var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            try{canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=.5f;camera.targetTexture=target;Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();System.IO.File.WriteAllBytes(output+name+".png",texture.EncodeToPNG());}
            finally{camera.targetTexture=null;RenderTexture.active=previous;canvas.renderMode=mode;canvas.worldCamera=oldCamera;canvas.planeDistance=distance;Object.Destroy(texture);target.Release();Object.Destroy(target);}
        }
        static void Click(string name)
        {
            Canvas.ForceUpdateCanvases();var go=GameObject.Find(name);Assert.That(go,Is.Not.Null,name);
            var pointer=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,go.transform.position)};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);Assert.That(hits,Is.Not.Empty,name);
            Assert.That(hits[0].gameObject,Is.EqualTo(go),name);ExecuteEvents.Execute(go,pointer,ExecuteEvents.pointerClickHandler);
        }
        [UnityTearDown]public IEnumerator Clean()
        {PlayerPrefs.DeleteKey(WorkshopBonusShop.Key);if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}

