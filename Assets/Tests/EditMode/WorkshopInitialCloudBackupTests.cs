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
    public sealed class WorkshopInitialCloudBackupFlowTests
    {
        private sealed class Store:IWorkshopInitialBackupStore
        {
            public int calls;public string user,payload,digest;
            public Func<Task<WorkshopInitialBackupReceipt>> action=()=>Task.FromResult(new WorkshopInitialBackupReceipt(true,new DateTime(2026,12,6,12,0,0,DateTimeKind.Utc)));
            public Task<WorkshopInitialBackupReceipt> CreateAndVerifyAsync(string uid,string data,string sha){calls++;user=uid;payload=data;digest=sha;return action();}
        }
        private Store store;private WorkshopInitialCloudBackup flow;private string uid,owner,data;private int protects,binds,captures;private bool protectFails,bindFails;
        [SetUp]public void Prepare()
        {
            store=new Store();uid="alice";owner="";data="{\"version\":1,\"entries\":[]}";protects=binds=captures=0;protectFails=bindFails=false;
            flow=new WorkshopInitialCloudBackup(store,()=>uid,()=>owner,()=>{captures++;return data;},value=>{if(bindFails)throw new IOException();binds++;owner=value;},value=>{Assert.That(store.calls,Is.EqualTo(protects));if(protectFails)throw new IOException();protects++;});
        }
        [Test]public async Task VerifiedCreationBindsOnlyTheIntendedAccountAfterServerProof()
        {await flow.CreateAsync();Assert.That(store.user,Is.EqualTo("alice"));Assert.That(store.payload,Is.EqualTo(data));Assert.That(store.digest,Is.EqualTo(WorkshopInitialCloudBackup.Digest(data)));Assert.That(protects,Is.EqualTo(1));Assert.That(owner,Is.EqualTo("alice"));Assert.That(flow.Verified.Created,Is.True);Assert.That(flow.IsBusy,Is.False);}
        [Test]public async Task GuestCannotUploadOrCaptureProgress()
        {uid=null;await flow.CreateAsync();Assert.That(store.calls+protects+captures+binds,Is.Zero);Assert.That(flow.Verified,Is.Null);}
        [Test]public async Task DifferentLocalOwnerCannotCopyProgressToAnotherAccount()
        {owner="bob";await flow.CreateAsync();Assert.That(store.calls+protects+captures+binds,Is.Zero);Assert.That(flow.Message,Does.Contain("another account"));}
        [Test]public async Task SafetyCopyFailurePreventsCloudWrites()
        {protectFails=true;await flow.CreateAsync();Assert.That(store.calls+binds,Is.Zero);Assert.That(flow.Verified,Is.Null);Assert.That(flow.IsBusy,Is.False);}
        [Test]public async Task OversizeUtf8PayloadIsRejectedBeforeAnyFileOrCloudWrite()
        {data=new string('é',225001);await flow.CreateAsync();Assert.That(store.calls+protects+binds,Is.Zero);Assert.That(flow.Verified,Is.Null);}
        [Test]public async Task EmptyPayloadCannotBecomeABackup()
        {data="";await flow.CreateAsync();Assert.That(store.calls+protects+binds,Is.Zero);}
        [Test]public async Task OfflineFailureNeverClaimsSuccessOrBindsAnAccount()
        {store.action=()=>Task.FromException<WorkshopInitialBackupReceipt>(new IOException());await flow.CreateAsync();Assert.That(flow.Verified,Is.Null);Assert.That(owner,Is.Empty);Assert.That(flow.Message,Does.Contain("unchanged"));Assert.That(flow.IsBusy,Is.False);}
        [Test]public async Task PrivateRulesFailureExplainsAccessWithoutChangingLocalOwnership()
        {store.action=()=>Task.FromException<WorkshopInitialBackupReceipt>(new WorkshopCloudAccessException());await flow.CreateAsync();Assert.That(flow.Message,Does.Contain("rules"));Assert.That(owner,Is.Empty);Assert.That(flow.Verified,Is.Null);}
        [Test]public async Task RetryAfterNetworkFailureCanCreateBackup()
        {store.action=()=>Task.FromException<WorkshopInitialBackupReceipt>(new IOException());await flow.CreateAsync();store.action=()=>Task.FromResult(new WorkshopInitialBackupReceipt(true,DateTime.UtcNow));await flow.CreateAsync();Assert.That(flow.Verified,Is.Not.Null);Assert.That(owner,Is.EqualTo("alice"));}
        [Test]public async Task AccountChangeDuringUploadCannotClaimOrBindSuccess()
        {var pending=new TaskCompletionSource<WorkshopInitialBackupReceipt>();store.action=()=>pending.Task;var operation=flow.CreateAsync();uid="bob";pending.SetResult(new WorkshopInitialBackupReceipt(true,DateTime.UtcNow));await operation;Assert.That(owner,Is.Empty);Assert.That(flow.Verified,Is.Null);Assert.That(flow.Message,Does.Contain("account changed"));}
        [Test]public async Task RepeatedTapsStartOnlyOneUpload()
        {var pending=new TaskCompletionSource<WorkshopInitialBackupReceipt>();store.action=()=>pending.Task;var operation=flow.CreateAsync();await flow.CreateAsync();Assert.That(store.calls,Is.EqualTo(1));Assert.That(protects,Is.EqualTo(1));pending.SetResult(new WorkshopInitialBackupReceipt(true,DateTime.UtcNow));await operation;}
        [Test]public async Task ExistingBackupIsReportedWithItsOriginalTime()
        {var old=new DateTime(2025,1,2,3,4,5,DateTimeKind.Utc);store.action=()=>Task.FromResult(new WorkshopInitialBackupReceipt(false,old));await flow.CreateAsync();Assert.That(flow.Verified.Created,Is.False);Assert.That(flow.Verified.CreatedUtc,Is.EqualTo(old));Assert.That(flow.Message,Does.Contain("Existing backup preserved"));}
        [Test]public async Task NullProofCannotBecomeSuccess()
        {store.action=()=>Task.FromResult<WorkshopInitialBackupReceipt>(null);await flow.CreateAsync();Assert.That(flow.Verified,Is.Null);Assert.That(binds,Is.Zero);}
        [Test]public async Task FailedLocalBindingDoesNotClaimVerifiedBackup()
        {bindFails=true;await flow.CreateAsync();Assert.That(flow.Verified,Is.Null);Assert.That(flow.IsBusy,Is.False);}
        [Test]public async Task OtherAccountsNeverSeePreviousAccountsSuccessStatus()
        {await flow.CreateAsync();Assert.That(flow.StatusFor("bob"),Does.Not.Contain("verified"));Assert.That(flow.StatusFor(null),Does.Not.Contain("verified"));}
        [Test]public void DigestMatchesTheStandardSha256Vector()
        {Assert.That(WorkshopInitialCloudBackup.Digest("abc"),Is.EqualTo("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad"));}
    }
    public sealed class WorkshopInitialCloudBackupUiTests:WorkshopRunTestIsolation
    {
        private sealed class Google:IWorkshopGoogleIdentity {public Task<string> GetIdTokenAsync(CancellationToken cancellation)=>Task.FromResult("test");public Task ClearSessionAsync()=>Task.CompletedTask;}
        private sealed class Auth:IWorkshopAccountAuthentication {public Task InitializeAsync()=>Task.CompletedTask;public WorkshopAccountIdentity Current=>new WorkshopAccountIdentity("test-alice","Test Player");public Task<WorkshopAccountIdentity> SignInAsync(string token)=>Task.FromResult(Current);public void SignOut(){}}
        private sealed class Store:IWorkshopInitialBackupStore {public readonly TaskCompletionSource<WorkshopInitialBackupReceipt> pending=new TaskCompletionSource<WorkshopInitialBackupReceipt>();public Task<WorkshopInitialBackupReceipt> CreateAndVerifyAsync(string user,string payload,string digest)=>pending.Task;}
        [UnityTest]public IEnumerator PhoneConnectedAccountFirstBackup(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);yield return new EnterPlayMode();yield return Review(540,960);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator TabletConnectedAccountFirstBackup(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);yield return new EnterPlayMode();yield return Review(1280,800);yield return new ExitPlayMode();}
        private static IEnumerator Review(int width,int height)
        {
            yield return null;float deadline=Time.realtimeSinceStartup+15;while(Object.FindFirstObjectByType<WorkshopHomeBootstrap>().IsStartupVisible && Time.realtimeSinceStartup<deadline)yield return null;
            var flow=new WorkshopAccountFlow(new Google(),new Auth(),()=>{});var initialized=flow.InitializeAsync();while(!initialized.IsCompleted)yield return null;
            var store=new Store();string owner="";var cloud=new WorkshopInitialCloudBackup(store,()=>flow.Account?.UserId,()=>owner,()=>"{\"version\":1,\"entries\":[]}",value=>owner=value,_=>{});
            WorkshopAccountSession.Instance.ConfigureForTests(flow,cloud);
            Click("Open Settings");Click("Open Profile");GameObject.Find("Nickname Input").GetComponent<InputField>().text="Keep draft";string wallet=PlayerPrefs.GetString(WorkshopEconomy.Key);
            Click("Open Google Account");yield return null;Assert.That(GameObject.Find("Create Initial Cloud Backup"),Is.Not.Null);
            Click("Create Initial Cloud Backup");yield return null;Assert.That(GameObject.Find("Disconnect Google").GetComponent<Button>().interactable,Is.False);Assert.That(GameObject.Find("Create Initial Cloud Backup").GetComponent<Button>().interactable,Is.False);
            Click("Account Back");Assert.That(GameObject.Find("Nickname Input").GetComponent<InputField>().text,Is.EqualTo("Keep draft"));Assert.That(PlayerPrefs.GetString(WorkshopEconomy.Key),Is.EqualTo(wallet));
            store.pending.SetResult(new WorkshopInitialBackupReceipt(true,DateTime.UtcNow));while(cloud.IsBusy)yield return null;
            Click("Open Google Account");yield return null;Assert.That(GameObject.Find("Account Backup Notice").GetComponent<Text>().text,Does.Contain("initial snapshot"));Assert.That(owner,Is.EqualTo("test-alice"));Assert.That(PlayerPrefs.GetString(WorkshopEconomy.Key),Is.EqualTo(wallet));
            Capture("InitialCloudBackup-"+width+"x"+height);
        }
        private static void Click(string name){var obj=GameObject.Find(name);Assert.That(obj,Is.Not.Null,name);obj.GetComponent<Button>().onClick.Invoke();}
        private static void Capture(string name)
        {
            var canvas=GameObject.Find("Home UI").GetComponent<Canvas>();var view=GameObject.Find("Home Camera").GetComponent<Camera>();var mode=canvas.renderMode;var camera=canvas.worldCamera;float distance=canvas.planeDistance;var previous=RenderTexture.active;
            var target=new RenderTexture(Screen.width,Screen.height,24);var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            try{canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=view;canvas.planeDistance=1;view.targetTexture=target;Canvas.ForceUpdateCanvases();view.Render();RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();File.WriteAllBytes("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/"+name+".png",texture.EncodeToPNG());}
            finally{view.targetTexture=null;RenderTexture.active=previous;canvas.renderMode=mode;canvas.worldCamera=camera;canvas.planeDistance=distance;Object.Destroy(texture);target.Release();Object.Destroy(target);}
        }
        [UnityTearDown]public IEnumerator Leave(){if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}
