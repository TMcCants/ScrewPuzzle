using System;
using System.Collections;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopAutomaticCloudSaveUiTests
    {
        private sealed class Google:IWorkshopGoogleIdentity {public Task<string> GetIdTokenAsync(CancellationToken cancellation)=>Task.FromResult("test");public Task ClearSessionAsync()=>Task.CompletedTask;}
        private sealed class Auth:IWorkshopAccountAuthentication {public Task InitializeAsync()=>Task.CompletedTask;public WorkshopAccountIdentity Current=>new WorkshopAccountIdentity("alice","Test Player");public Task<WorkshopAccountIdentity> SignInAsync(string token)=>Task.FromResult(Current);public void SignOut(){}}
        private sealed class Initial:IWorkshopInitialBackupStore {public Task<WorkshopInitialBackupReceipt> CreateAndVerifyAsync(string u,string p,string d)=>throw new InvalidOperationException("No initial uploads in this test.");}
        private sealed class Store:IWorkshopAutomaticSaveStore
        {
            public int writes;public WorkshopCloudRestoreProof remote;
            public Task<WorkshopCloudRestoreProof> ReadAsync(string uid)=>Task.FromResult(remote);
            public Task<WorkshopCloudRestoreProof> WriteAsync(string uid,string payload,string digest,long expected)
            {if(remote.Revision!=expected)throw new WorkshopCloudConflictException();writes++;remote=new WorkshopCloudRestoreProof(uid,payload,digest,DateTime.UtcNow,expected+1,true);return Task.FromResult(remote);}
        }
        [SetUp]public void ClearFreshTestProfile()
        {
            if(Application.isPlaying)return;
            foreach(string key in WorkshopLocalSaveBackup.KnownKeys().Keys)PlayerPrefs.DeleteKey(key);
            foreach(string key in new[]{WorkshopRestoreCommit.EligibilityKey,WorkshopRestoreCommit.BaselineKey,WorkshopRestoreCommit.RestoredKey,WorkshopCloudBackupSafety.OwnerKey,WorkshopCloudBackupSafety.PendingOwnerKey})PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }
        [UnityTest]public IEnumerator PhoneContinueSettingsAndCombinedRecovery(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);yield return new EnterPlayMode();yield return Review(540,960);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator TabletContinueSettingsAndCombinedRecovery(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);yield return new EnterPlayMode();yield return Review(1280,800);yield return new ExitPlayMode();}
        private static IEnumerator Review(int width,int height)
        {
            yield return WaitForHome();Assert.That(WorkshopRestoreCommit.IsFresh(),Is.True);
            var flow=new WorkshopAccountFlow(new Google(),new Auth(),()=>{});var init=flow.InitializeAsync();while(!init.IsCompleted)yield return null;
            string payload=RestoreFixture.Payload();var store=new Store {remote=new WorkshopCloudRestoreProof("alice",payload,WorkshopInitialCloudBackup.Digest(payload),DateTime.UtcNow,7,true)};
            WorkshopCloudSyncState state=null;
            var automatic=new WorkshopAutomaticCloudSave(store,()=>flow.Account?.UserId,()=>WorkshopCloudBackupSafety.Owner,()=>JsonUtility.ToJson(WorkshopLocalSaveBackup.Capture()),WorkshopRestoreCommit.IsFresh,_=>state,(_,value)=>state=value,WorkshopCloudBackupSafety.Bind,()=>PlayerPrefs.GetString(WorkshopRestoreCommit.RestoredKey));
            var cloud=new WorkshopInitialCloudBackup(new Initial(),()=>flow.Account?.UserId,()=>WorkshopCloudBackupSafety.Owner,()=>JsonUtility.ToJson(WorkshopLocalSaveBackup.Capture()),WorkshopCloudBackupSafety.Bind,WorkshopCloudBackupSafety.Protect);
            var restore=new WorkshopCloudRestore(store,()=>flow.Account?.UserId,()=>WorkshopCloudBackupSafety.Owner,()=>WorkshopRestoreSnapshot.Fingerprint(WorkshopLocalSaveBackup.Capture()),WorkshopRestoreCommit.IsFresh,WorkshopRestoreCommit.Apply) {AfterRestore=automatic.AcknowledgeRestore};
            WorkshopAccountSession.Instance.ConfigureForTests(flow,cloud,restore,automatic);
            var check=automatic.TickAsync();while(!check.IsCompleted)yield return null;
            float until=Time.realtimeSinceStartup+10;while(GameObject.Find("Confirm Cloud Restore")==null && Time.realtimeSinceStartup<until)yield return null;
            yield return null;Assert.That(restore.CanConfirm,Is.True);Assert.That(GameObject.Find("Page Title").GetComponent<Text>().text,Is.EqualTo("CONTINUE YOUR SAVED GAME"));
            Assert.That(store.writes,Is.Zero);Assert.That(WorkshopEconomy.Coins,Is.Zero);Capture("AutomaticCloudSave-Continue-"+width+"x"+height);
            Click("Cancel Cloud Restore");yield return null;Assert.That(WorkshopEconomy.Coins,Is.Zero);
            Click("Account Back");Click("Cancel Nickname");Click("Settings Cloud Save");yield return null;
            Assert.That(GameObject.Find("Cloud Save Status"),Is.Not.Null);Click("Cloud Save Recovery");yield return null;
            Assert.That(GameObject.Find("Purchase Recovery Status").GetComponent<Text>().text,Does.Contain("No real-money purchases"));Capture("AutomaticCloudSave-Recovery-"+width+"x"+height);
            Click("Recovery Continue Game");yield return null;Assert.That(restore.CanConfirm,Is.True);Click("Confirm Cloud Restore");yield return null;yield return WaitForHome();
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(123));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(4));
            WorkshopEconomy.SpendCoins(23,"automatic-ui-spend");WorkshopEconomy.ConsumeTool(WorkshopBooster.Broom,"automatic-ui-tool");
            var save=automatic.TickAsync(true);while(!save.IsCompleted)yield return null;
            Assert.That(WorkshopRestoreSnapshot.Parse(store.remote.Payload).Coins,Is.EqualTo(100));Assert.That(WorkshopRestoreSnapshot.Parse(store.remote.Payload).Brooms,Is.EqualTo(3));Assert.That(state.revision,Is.GreaterThan(7));
            Click("Open Settings");Capture("AutomaticCloudSave-Settings-"+width+"x"+height);Click("Settings Cloud Save");yield return null;
            Assert.That(GameObject.Find("Cloud Save Status").GetComponent<Text>().text,Does.Contain("Saved to your account"));Capture("AutomaticCloudSave-Saved-"+width+"x"+height);
        }
        private static IEnumerator WaitForHome()
        {float end=Time.realtimeSinceStartup+18;while((Object.FindFirstObjectByType<WorkshopHomeBootstrap>()==null || Object.FindFirstObjectByType<WorkshopHomeBootstrap>().IsStartupVisible) && Time.realtimeSinceStartup<end)yield return null;Assert.That(GameObject.Find("Home Play"),Is.Not.Null);}
        private static void Click(string name){var obj=GameObject.Find(name);Assert.That(obj,Is.Not.Null,name);var button=obj.GetComponent<Button>();Assert.That(button.interactable,Is.True,name);button.onClick.Invoke();}
        private static void Capture(string name)
        {
            var canvas=GameObject.Find("Home UI").GetComponent<Canvas>();var view=GameObject.Find("Home Camera").GetComponent<Camera>();var mode=canvas.renderMode;var camera=canvas.worldCamera;float distance=canvas.planeDistance;var previous=RenderTexture.active;
            var target=new RenderTexture(Screen.width,Screen.height,24);var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            try{canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=view;canvas.planeDistance=1;view.targetTexture=target;Canvas.ForceUpdateCanvases();view.Render();RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();File.WriteAllBytes("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/"+name+".png",texture.EncodeToPNG());}
            finally{view.targetTexture=null;RenderTexture.active=previous;canvas.renderMode=mode;canvas.worldCamera=camera;canvas.planeDistance=distance;Object.Destroy(texture);target.Release();Object.Destroy(target);}
        }
    }
}

