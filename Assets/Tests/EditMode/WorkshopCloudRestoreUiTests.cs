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
    public sealed class WorkshopCloudRestoreUiTests
    {
        private sealed class Google:IWorkshopGoogleIdentity {public Task<string> GetIdTokenAsync(CancellationToken cancellation)=>Task.FromResult("test");public Task ClearSessionAsync()=>Task.CompletedTask;}
        private sealed class Auth:IWorkshopAccountAuthentication {public Task InitializeAsync()=>Task.CompletedTask;public WorkshopAccountIdentity Current=>new WorkshopAccountIdentity("alice","Test Player");public Task<WorkshopAccountIdentity> SignInAsync(string token)=>Task.FromResult(Current);public void SignOut(){}}
        private sealed class Backup:IWorkshopInitialBackupStore {public Task<WorkshopInitialBackupReceipt> CreateAndVerifyAsync(string user,string payload,string digest)=>throw new InvalidOperationException("This UI test must not upload.");}
        private sealed class Restore:IWorkshopCloudRestoreStore {public Task<WorkshopCloudRestoreProof> ReadAsync(string uid)=>Task.FromResult(RestoreFixture.Proof());}
        [SetUp]public void ClearIsolatedProfile()
        {
            // Unity reruns NUnit setup after EnterPlayMode; don't erase the baseline
            // that the real Home startup just created in that resumed test.
            if(Application.isPlaying)return;
            foreach(var key in WorkshopLocalSaveBackup.KnownKeys().Keys)PlayerPrefs.DeleteKey(key);
            foreach(string key in new[]{WorkshopRestoreCommit.EligibilityKey,WorkshopRestoreCommit.BaselineKey,WorkshopRestoreCommit.RestoredKey,WorkshopCloudBackupSafety.OwnerKey,WorkshopCloudBackupSafety.PendingOwnerKey})PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }
        [UnityTest]public IEnumerator PhoneReviewCancelAndRestore(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);yield return new EnterPlayMode();yield return Review(540,960);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator TabletReviewCancelAndRestore(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);yield return new EnterPlayMode();yield return Review(1280,800);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator DamagedRecoveryJournalBlocksGameplayUntilItCanFinish()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);yield return new EnterPlayMode();yield return WaitForHome();
            string directory=Path.Combine(Path.GetTempPath(),"UnscrewRestoreUi-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(directory);
            WorkshopRestoreCommit.TestDirectory=directory;
            try
            {
                File.WriteAllText(Path.Combine(directory,"pending.json"),"{}");UnityEngine.SceneManagement.SceneManager.LoadScene(ThreeDBoardNavigation.Home);yield return null;yield return null;
                Assert.That(WorkshopRestoreCommit.RecoveryBlocked,Is.True);Assert.That(GameObject.Find("Home Play"),Is.Null);Assert.That(GameObject.Find("Retry Restore Recovery"),Is.Not.Null);
                // Repair only the fake test journal, never a player's live restore journal.
                File.Delete(Path.Combine(directory,"pending.json"));Click("Retry Restore Recovery");yield return null;yield return WaitForHome();Assert.That(WorkshopRestoreCommit.RecoveryBlocked,Is.False);
            }
            finally
            {
                if(File.Exists(Path.Combine(directory,"pending.json")))File.Delete(Path.Combine(directory,"pending.json"));
                WorkshopRestoreCommit.Recover();WorkshopRestoreCommit.TestDirectory=null;Directory.Delete(directory);
            }
            yield return new ExitPlayMode();
        }
        private static IEnumerator Review(int width,int height)
        {
            yield return WaitForHome();Assert.That(WorkshopRestoreCommit.IsFresh(),Is.True,"eligibility="+PlayerPrefs.GetString(WorkshopRestoreCommit.EligibilityKey)+"; baseline="+PlayerPrefs.GetString(WorkshopRestoreCommit.BaselineKey)+"; current="+WorkshopRestoreSnapshot.Fingerprint(WorkshopLocalSaveBackup.Capture())+"; keys="+string.Join(",",WorkshopLocalSaveBackup.Capture().entries.ConvertAll(e=>e.key)));
            var auth=new WorkshopAccountFlow(new Google(),new Auth(),()=>{});var initialized=auth.InitializeAsync();while(!initialized.IsCompleted)yield return null;
            var cloud=new WorkshopInitialCloudBackup(new Backup(),()=>auth.Account?.UserId,()=>WorkshopCloudBackupSafety.Owner,()=>JsonUtility.ToJson(WorkshopLocalSaveBackup.Capture()),WorkshopCloudBackupSafety.Bind,WorkshopCloudBackupSafety.Protect);
            var restore=new WorkshopCloudRestore(new Restore(),()=>auth.Account?.UserId,()=>WorkshopCloudBackupSafety.Owner,()=>WorkshopRestoreSnapshot.Fingerprint(WorkshopLocalSaveBackup.Capture()),WorkshopRestoreCommit.IsFresh,WorkshopRestoreCommit.Apply);
            WorkshopAccountSession.Instance.ConfigureForTests(auth,cloud,restore);
            Click("Open Settings");Click("Open Profile");Click("Open Google Account");yield return null;Capture("SafeRestore-Account-"+width+"x"+height);
            Click("Open Cloud Restore");Click("Check Cloud Backup");yield return null;
            Assert.That(GameObject.Find("Restore Review").GetComponent<Text>().text,Does.Contain("Coins: 123"));Assert.That(WorkshopEconomy.Coins,Is.Zero);
            Click("Cancel Cloud Restore");yield return null;Assert.That(WorkshopEconomy.Coins,Is.Zero);Assert.That(restore.CanConfirm,Is.False);
            Click("Open Cloud Restore");Click("Check Cloud Backup");yield return null;Capture("SafeRestore-Review-"+width+"x"+height);
            Click("Confirm Cloud Restore");yield return null;yield return WaitForHome();restore.Confirm();
            Assert.That(restore.Restored,Is.True);Assert.That(WorkshopEconomy.Coins,Is.EqualTo(123));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(4));Assert.That(WorkshopLevelProgress.IsCompleted("toy-shop-001"),Is.True);
            WorkshopEconomy.SpendCoins(23,"ui-after-restore");WorkshopEconomy.ConsumeTool(WorkshopBooster.Broom,"ui-after-restore");
            var second=new WorkshopCloudRestore(new Restore(),()=>"alice",()=>WorkshopCloudBackupSafety.Owner,()=>WorkshopRestoreSnapshot.Fingerprint(WorkshopLocalSaveBackup.Capture()),WorkshopRestoreCommit.IsFresh,WorkshopRestoreCommit.Apply);
            var check=second.CheckAsync();while(!check.IsCompleted)yield return null;second.Confirm();Assert.That(second.CanConfirm,Is.False);Assert.That(WorkshopEconomy.Coins,Is.EqualTo(100));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(3));
            Click("Open Settings");Click("Open Profile");Click("Open Google Account");Click("Open Cloud Restore");Click("Check Cloud Backup");yield return null;Capture("SafeRestore-Protected-"+width+"x"+height);
        }
        private static IEnumerator WaitForHome()
        {
            float deadline=Time.realtimeSinceStartup+18;
            while((Object.FindFirstObjectByType<WorkshopHomeBootstrap>()==null || Object.FindFirstObjectByType<WorkshopHomeBootstrap>().IsStartupVisible) && Time.realtimeSinceStartup<deadline)yield return null;
            Assert.That(Object.FindFirstObjectByType<WorkshopHomeBootstrap>(),Is.Not.Null);Assert.That(GameObject.Find("Home Play"),Is.Not.Null);
        }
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


