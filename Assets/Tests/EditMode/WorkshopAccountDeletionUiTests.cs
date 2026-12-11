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
    public sealed class WorkshopAccountDeletionUiTests
    {
        private sealed class Google:IWorkshopGoogleIdentity {public Task<string> GetIdTokenAsync(CancellationToken cancellation)=>Task.FromResult("test");public Task ClearSessionAsync()=>Task.CompletedTask;}
        private sealed class Auth:IWorkshopAccountAuthentication
        {private WorkshopAccountIdentity account=new WorkshopAccountIdentity("alice","Test Player");public Task InitializeAsync()=>Task.CompletedTask;public WorkshopAccountIdentity Current=>account;public Task<WorkshopAccountIdentity> SignInAsync(string token)=>Task.FromResult(Current);public void SignOut(){account=null;}}
        private sealed class Initial:IWorkshopInitialBackupStore {public Task<WorkshopInitialBackupReceipt> CreateAndVerifyAsync(string u,string p,string d)=>throw new InvalidOperationException("No initial upload in deletion UI tests.");}
        private sealed class Journal:IWorkshopDeletionJournal
        {private readonly WorkshopDeletionJournal disk=new WorkshopDeletionJournal();public WorkshopDeletionIntent Read()=>disk.Read();public void Write(WorkshopDeletionIntent next)=>disk.Write(next);public void Clear()=>disk.Clear();}
        private sealed class Requests:IWorkshopDeletionRequestStore
        {public int calls;public readonly TaskCompletionSource<WorkshopDeletionReceipt> pending=new TaskCompletionSource<WorkshopDeletionReceipt>();public Task<WorkshopDeletionReceipt> SubmitAndVerifyAsync(string uid){calls++;return pending.Task;}}
        private sealed class CloudSpy:IWorkshopAutomaticSaveStore
        {
            public int reads,writes;public WorkshopCloudRestoreProof proof;
            public Task<WorkshopCloudRestoreProof> ReadAsync(string uid){reads++;return Task.FromResult(proof);}
            public Task<WorkshopCloudRestoreProof> WriteAsync(string uid,string payload,string digest,long revision){writes++;throw new InvalidOperationException("Unexpected cloud write during deletion.");}
        }
        [SetUp]public void ClearTestProfile()
        {
            if(Application.isPlaying)return;
            foreach(string key in WorkshopLocalSaveBackup.KnownKeys().Keys)PlayerPrefs.DeleteKey(key);
            foreach(string key in new[]{WorkshopDeletionJournal.Key,WorkshopCloudBackupSafety.OwnerKey,WorkshopCloudBackupSafety.PendingOwnerKey,WorkshopRestoreCommit.EligibilityKey,WorkshopRestoreCommit.BaselineKey,WorkshopRestoreCommit.RestoredKey})PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }
        [UnityTest]public IEnumerator PhoneReviewCancelPauseAndConfirmedRequest(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);yield return new EnterPlayMode();yield return Review(540,960);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator TabletReviewCancelPauseAndConfirmedRequest(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);yield return new EnterPlayMode();yield return Review(1280,800);yield return new ExitPlayMode();}
        private static IEnumerator Review(int width,int height)
        {
            yield return null;float end=Time.realtimeSinceStartup+18;while(Object.FindFirstObjectByType<WorkshopHomeBootstrap>().IsStartupVisible && Time.realtimeSinceStartup<end)yield return null;
            var flow=new WorkshopAccountFlow(new Google(),new Auth(),()=>{});var init=flow.InitializeAsync();while(!init.IsCompleted)yield return null;
            string payload=JsonUtility.ToJson(WorkshopLocalSaveBackup.Capture());var spy=new CloudSpy {proof=new WorkshopCloudRestoreProof("alice",payload,WorkshopInitialCloudBackup.Digest(payload),DateTime.UtcNow,1,true)};
            WorkshopCloudSyncState state=null;var automatic=new WorkshopAutomaticCloudSave(spy,()=>flow.Account?.UserId,()=>WorkshopCloudBackupSafety.EffectiveOwner,()=>JsonUtility.ToJson(WorkshopLocalSaveBackup.Capture()),WorkshopRestoreCommit.IsFresh,_=>state,(_,value)=>state=value,WorkshopCloudBackupSafety.Bind,()=>PlayerPrefs.GetString(WorkshopRestoreCommit.RestoredKey));
            var initial=new WorkshopInitialCloudBackup(new Initial(),()=>flow.Account?.UserId,()=>WorkshopCloudBackupSafety.EffectiveOwner,()=>JsonUtility.ToJson(WorkshopLocalSaveBackup.Capture()),WorkshopCloudBackupSafety.Bind,WorkshopCloudBackupSafety.Protect);
            var requests=new Requests();var journal=new Journal();int identities=0;
            string root=Path.Combine(Path.GetTempPath(),"UnscrewDeleteUi-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);Directory.CreateDirectory(Path.Combine(root,"CloudBackupSafety"));File.WriteAllText(Path.Combine(root,"CloudBackupSafety","fixture.json"),"test fixture");WorkshopDeletionLocalData.TestRoot=root;WorkshopDeletionJournal.TestRoot=root;
            var deletion=new WorkshopAccountDeletion(requests,journal,()=>flow.Account?.UserId,()=>WorkshopCloudBackupSafety.EffectiveOwner,()=>flow.IsBusy || automatic.IsBusy,_=>{identities++;return Task.CompletedTask;},WorkshopDeletionLocalData.Clear,async uid=>{await flow.DisconnectAsync();Assert.That(flow.Account,Is.Null);});
            WorkshopAccountSession.Instance.ConfigureForTests(flow,initial,automatic:automatic,deletion:deletion);
            try
            {
                var synced=automatic.TickAsync(true);while(!synced.IsCompleted)yield return null;
                Click("Open Settings");Click("Settings Cloud Save");Click("Open Account Deletion");yield return null;
                string wallet=PlayerPrefs.GetString(WorkshopEconomy.Key);Assert.That(deletion.HoldsSaving,Is.True);Assert.That(GameObject.Find("Deletion Request Explanation").GetComponent<Text>().text,Does.Contain("Google account is not deleted"));
                Assert.That(GameObject.Find("Confirm Account Deletion Request").GetComponent<Button>().interactable,Is.False);int reads=spy.reads;
                WorkshopAccountSession.Instance.RequestAutomaticSave(true);yield return null;Assert.That(spy.reads,Is.EqualTo(reads));Assert.That(spy.writes,Is.Zero);Capture("AccountDeletion-Review-"+width+"x"+height);
                Click("Cancel Account Deletion");yield return null;Assert.That(deletion.HoldsSaving,Is.False);Assert.That(PlayerPrefs.GetString(WorkshopEconomy.Key),Is.EqualTo(wallet));Assert.That(requests.calls,Is.Zero);
                Click("Open Account Deletion");GameObject.Find("Deletion Confirmation").GetComponent<InputField>().text="delete";yield return null;Assert.That(GameObject.Find("Confirm Account Deletion Request").GetComponent<Button>().interactable,Is.False);
                GameObject.Find("Deletion Confirmation").GetComponent<InputField>().text="DELETE";yield return null;Click("Confirm Account Deletion Request");yield return null;
                Assert.That(requests.calls,Is.EqualTo(1));Assert.That(identities,Is.EqualTo(1));Assert.That(deletion.BlocksGameplay,Is.True);Assert.That(PlayerPrefs.GetString(WorkshopEconomy.Key),Is.EqualTo(wallet));Assert.That(GameObject.Find("Cancel Account Deletion"),Is.Null);
                WorkshopAccountSession.Instance.RequestAutomaticSave(true);Assert.That(spy.reads,Is.EqualTo(reads));
                requests.pending.SetResult(new WorkshopDeletionReceipt("alice",DateTime.UtcNow));while(deletion.IsBusy)yield return null;yield return null;
                Assert.That(deletion.Submitted,Is.True);Assert.That(flow.Account,Is.Null);Assert.That(journal.Read(),Is.Null);Assert.That(PlayerPrefs.HasKey(WorkshopEconomy.Key),Is.False);Assert.That(Directory.Exists(Path.Combine(root,"CloudBackupSafety")),Is.False);
                Assert.That(GameObject.Find("Deletion Request Explanation").GetComponent<Text>().text,Does.Contain("within 7 days"));Capture("AccountDeletion-Submitted-"+width+"x"+height);
                Click("Account Deletion Done");yield return null;Assert.That(GameObject.Find("Home Play"),Is.Not.Null);
            }
            finally
            {
                WorkshopDeletionLocalData.TestRoot=null;WorkshopDeletionJournal.TestRoot=null;
                if(!Path.GetFileName(root).StartsWith("UnscrewDeleteUi-") || !Path.GetFullPath(root).StartsWith(Path.GetFullPath(Path.GetTempPath()),StringComparison.OrdinalIgnoreCase))throw new IOException();
                Directory.Delete(root,true);
            }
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
