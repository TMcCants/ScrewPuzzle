using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    public sealed class WorkshopGoogleAccountFlowTests
    {
        private sealed class Google:IWorkshopGoogleIdentity
        {
            public int requests,clears;public Func<Task<string>> request=()=>Task.FromResult("test-id-token");public bool failClear;
            public Task<string> GetIdTokenAsync(CancellationToken token){requests++;return request();}
            public Task ClearSessionAsync(){clears++;if(failClear)throw new InvalidOperationException();return Task.CompletedTask;}
        }
        private sealed class Auth:IWorkshopAccountAuthentication
        {
            public int initialized,signIns,signOuts;public bool failInit,failSignIn;public WorkshopAccountIdentity Current {get;set;}
            public Task InitializeAsync(){initialized++;if(failInit)throw new InvalidOperationException();return Task.CompletedTask;}
            public Task<WorkshopAccountIdentity> SignInAsync(string token){signIns++;if(failSignIn)throw new InvalidOperationException();Current=new WorkshopAccountIdentity("test-user","Player");return Task.FromResult(Current);}
            public void SignOut(){signOuts++;Current=null;}
        }
        [Test]public async Task SuccessfulConnectionProtectsSaveBeforeAnyAuthentication()
        {
            var auth=new Auth();var google=new Google();int backups=0;
            var flow=new WorkshopAccountFlow(google,auth,()=>{Assert.That(auth.initialized+google.requests,Is.Zero);backups++;});
            await flow.ConnectAsync();Assert.That(backups,Is.EqualTo(1));Assert.That(auth.signIns,Is.EqualTo(1));Assert.That(flow.Account.UserId,Is.EqualTo("test-user"));Assert.That(flow.IsBusy,Is.False);
        }
        [Test]public async Task CancelledChooserKeepsGuestAndAllowsRetry()
        {
            var auth=new Auth();var google=new Google{request=()=>Task.FromCanceled<string>(new CancellationToken(true))};
            var flow=new WorkshopAccountFlow(google,auth,()=>{});await flow.ConnectAsync();Assert.That(flow.Account,Is.Null);Assert.That(auth.signIns,Is.Zero);Assert.That(flow.Message,Does.Contain("cancelled"));
            google.request=()=>Task.FromResult("retry-token");await flow.ConnectAsync();Assert.That(flow.Account,Is.Not.Null);
        }
        [Test]public async Task BackupFailureStopsAuthenticationAndNativeChooser()
        {
            var auth=new Auth();var google=new Google();var flow=new WorkshopAccountFlow(google,auth,()=>throw new IOException());await flow.ConnectAsync();
            Assert.That(auth.initialized+auth.signIns+google.requests,Is.Zero);Assert.That(flow.IsBusy,Is.False);Assert.That(flow.Account,Is.Null);
        }
        [Test]public async Task InitializationFailureAllowsGuestPlayAndRetry()
        {
            var auth=new Auth{failInit=true};var google=new Google();var flow=new WorkshopAccountFlow(google,auth,()=>{});await flow.InitializeAsync();Assert.That(flow.IsReady,Is.False);Assert.That(flow.IsBusy,Is.False);
            auth.failInit=false;await flow.ConnectAsync();Assert.That(flow.Account,Is.Not.Null);
        }
        [Test]public async Task EmptyTokenNeverReachesFirebase()
        {
            var auth=new Auth();var google=new Google{request=()=>Task.FromResult("")};var flow=new WorkshopAccountFlow(google,auth,()=>{});await flow.ConnectAsync();Assert.That(auth.signIns,Is.Zero);Assert.That(flow.Account,Is.Null);
        }
        [Test]public async Task AuthenticationFailureDoesNotClaimCloudBackupOrConnection()
        {
            var auth=new Auth{failSignIn=true};var flow=new WorkshopAccountFlow(new Google(),auth,()=>{});await flow.ConnectAsync();Assert.That(flow.Account,Is.Null);Assert.That(flow.Message,Does.Contain("local progress is unchanged"));Assert.That(flow.IsBusy,Is.False);
        }
        [Test]public async Task RepeatedTapsCannotStartTwoConcurrentRequests()
        {
            var pending=new TaskCompletionSource<string>();var auth=new Auth();var google=new Google{request=()=>pending.Task};int backups=0;
            var flow=new WorkshopAccountFlow(google,auth,()=>backups++);var first=flow.ConnectAsync();await flow.ConnectAsync();await flow.DisconnectAsync();
            Assert.That(google.requests,Is.EqualTo(1));Assert.That(backups,Is.EqualTo(1));Assert.That(auth.signOuts,Is.Zero);
            pending.SetResult("test-token");await first;Assert.That(auth.signIns,Is.EqualTo(1));
        }
        [Test]public async Task PersistedAuthenticationRestoresAccountWithoutNewChooser()
        {
            var auth=new Auth{Current=new WorkshopAccountIdentity("existing","Returning Player")};var google=new Google();var flow=new WorkshopAccountFlow(google,auth,()=>{});
            await flow.InitializeAsync();await flow.InitializeAsync();await flow.ConnectAsync();Assert.That(flow.Account.UserId,Is.EqualTo("existing"));Assert.That(auth.initialized,Is.EqualTo(1));Assert.That(google.requests,Is.Zero);
        }
        [Test]public async Task SignOutClearsProviderSessionWithoutChangingGameplay()
        {
            var auth=new Auth();var google=new Google();var flow=new WorkshopAccountFlow(google,auth,()=>{});await flow.ConnectAsync();await flow.DisconnectAsync();
            Assert.That(auth.signOuts,Is.EqualTo(1));Assert.That(google.clears,Is.EqualTo(1));Assert.That(flow.Account,Is.Null);Assert.That(flow.Message,Does.Contain("progress remains"));
        }
        [Test]public async Task FailedProviderClearDoesNotResurrectSignedOutAccount()
        {
            var auth=new Auth();var google=new Google{failClear=true};var flow=new WorkshopAccountFlow(google,auth,()=>{});await flow.ConnectAsync();await flow.DisconnectAsync();Assert.That(flow.Account,Is.Null);Assert.That(flow.IsBusy,Is.False);
        }
        [Test]public async Task CancelledCallerDoesNotOpenChooser()
        {
            var auth=new Auth();var google=new Google();var flow=new WorkshopAccountFlow(google,auth,()=>{});await flow.ConnectAsync(new CancellationToken(true));Assert.That(google.requests,Is.Zero);Assert.That(auth.signIns,Is.Zero);
        }
    }
    public sealed class WorkshopGoogleAccountBackupTests
    {
        private readonly Dictionary<string,string> originalStrings=new Dictionary<string,string>();
        private readonly Dictionary<string,int?> originalInts=new Dictionary<string,int?>();
        private string directory;
        [SetUp]public void Prepare()
        {
            directory=Path.Combine(Application.temporaryCachePath,"AccountBackupTests-"+Guid.NewGuid().ToString("N"));
            foreach(string key in new[]{WorkshopEconomy.Key,WorkshopLives.Key,WorkshopPlayerProfile.NameKey,"ScrewPuzzle.Level.Run.v1.seaside-workshop-012",WorkshopProfileIcons.SelectionKey,WorkshopProfileFrames.SelectionKey,WorkshopProgressionPaths.Key})
                originalStrings[key]=PlayerPrefs.HasKey(key)?PlayerPrefs.GetString(key):null;
            foreach(string key in new[]{WorkshopLevelProgress.MigrationKey,WorkshopLevelProgress.UnlockKey,"ScrewPuzzle.Level.Completed.v1.seaside-workshop-012"})originalInts[key]=PlayerPrefs.HasKey(key)?(int?)PlayerPrefs.GetInt(key):null;
            PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":123,\"brooms\":4,\"magnets\":5,\"drills\":6}");
            PlayerPrefs.SetString(WorkshopLives.Key,"{\"count\":3}");PlayerPrefs.SetString(WorkshopPlayerProfile.NameKey,"Keep my name");
            PlayerPrefs.SetString("ScrewPuzzle.Level.Run.v1.seaside-workshop-012","{\"actions\":[1,4,8],\"attemptId\":\"preserve-this\"}");
            PlayerPrefs.SetString(WorkshopProfileIcons.SelectionKey,"radio");PlayerPrefs.SetString(WorkshopProfileFrames.SelectionKey,"gold");PlayerPrefs.SetString(WorkshopProgressionPaths.Key,"preserve paths");
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,0);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,35);PlayerPrefs.SetInt("ScrewPuzzle.Level.Completed.v1.seaside-workshop-012",1);
        }
        [TearDown]public void Restore()
        {
            foreach(var pair in originalStrings)if(pair.Value==null)PlayerPrefs.DeleteKey(pair.Key);else PlayerPrefs.SetString(pair.Key,pair.Value);
            foreach(var pair in originalInts)if(!pair.Value.HasValue)PlayerPrefs.DeleteKey(pair.Key);else PlayerPrefs.SetInt(pair.Key,pair.Value.Value);
            PlayerPrefs.Save();if(Directory.Exists(directory))Directory.Delete(directory,true);
        }
        [Test]public void CapturePreservesRawWalletLivesRunProfileAndProgressWithoutMigration()
        {
            var snapshot=WorkshopLocalSaveBackup.Capture();
            foreach(string key in originalStrings.Keys)Assert.That(snapshot.entries.Single(e=>e.key==key).text,Is.EqualTo(PlayerPrefs.GetString(key)),key);
            Assert.That(snapshot.entries.Single(e=>e.key==WorkshopLevelProgress.UnlockKey).number,Is.EqualTo(35));
            Assert.That(PlayerPrefs.GetInt(WorkshopLevelProgress.MigrationKey),Is.Zero,"Capture must not migrate progress");
            Assert.That(PlayerPrefs.GetString(WorkshopProgressionPaths.Key),Is.EqualTo("preserve paths"));
            Assert.That(snapshot.entries.Select(e=>e.key).Distinct().Count(),Is.EqualTo(snapshot.entries.Count));
        }
        [Test]public void SafetyFileIsValidAndFirstSnapshotCannotBeOverwrittenByLaterLogin()
        {
            string path=WorkshopLocalSaveBackup.CreateOnce(directory),first=File.ReadAllText(path);PlayerPrefs.SetString(WorkshopEconomy.Key,"new local balance");WorkshopLocalSaveBackup.CreateOnce(directory);
            Assert.That(File.ReadAllText(path),Is.EqualTo(first));var saved=JsonUtility.FromJson<WorkshopLocalSaveBackup.Snapshot>(first);Assert.That(saved.version,Is.EqualTo(1));Assert.That(saved.entries.Any(e=>e.key==WorkshopEconomy.Key),Is.True);
            Assert.That(PlayerPrefs.GetString(WorkshopEconomy.Key),Is.EqualTo("new local balance"));
        }
        [Test]public void CorruptSafetyFileIsPreservedAndConnectionMustFailSafely()
        {
            Directory.CreateDirectory(directory);string path=Path.Combine(directory,"before-google-sign-in-v1.json");File.WriteAllText(path,"null");Assert.Throws<IOException>(()=>WorkshopLocalSaveBackup.CreateOnce(directory));Assert.That(File.ReadAllText(path),Is.EqualTo("null"));
        }
    }
    public sealed class WorkshopGoogleAccountUiTests:WorkshopRunTestIsolation
    {
        [UnityTest]public IEnumerator PhoneProfileAccountGuestRoundTrip(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);yield return new EnterPlayMode();yield return Review(540,960);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator TabletProfileAccountGuestRoundTrip(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);yield return new EnterPlayMode();yield return Review(1280,800);yield return new ExitPlayMode();}
        private static IEnumerator Review(int width,int height)
        {
            Assert.That(Application.isPlaying,Is.True);yield return null;yield return null;
            float deadline=Time.realtimeSinceStartup+15;
            while(Object.FindFirstObjectByType<WorkshopHomeBootstrap>().IsStartupVisible && Time.realtimeSinceStartup<deadline)yield return null;
            Assert.That(GameObject.Find("Unscrew Wonders Opening"),Is.Null);
            Click("Open Settings");Click("Open Profile");GameObject.Find("Nickname Input").GetComponent<InputField>().text="Draft survives";
            string wallet=PlayerPrefs.GetString(WorkshopEconomy.Key);float time=Time.timeScale;
            Click("Open Google Account");yield return null;Assert.That(GameObject.Find("Account Page"),Is.Not.Null);Assert.That(GameObject.Find("Account Backup Notice").GetComponent<Text>().text,Does.Contain("saved on this device"));
            Assert.That(GameObject.Find("Connect Google").GetComponent<Button>().interactable,Is.False,"Editor must not pretend to sign in");
            Assert.That(PlayerPrefs.GetString(WorkshopEconomy.Key),Is.EqualTo(wallet));Assert.That(Time.timeScale,Is.EqualTo(time));
            Capture("GoogleAccount-"+width+"x"+height);
            Click("Account Back");Assert.That(GameObject.Find("Nickname Input").GetComponent<InputField>().text,Is.EqualTo("Draft survives"));
            Assert.That(PlayerPrefs.GetString(WorkshopEconomy.Key),Is.EqualTo(wallet));
        }
        private static void Click(string name)
        {
            var obj=GameObject.Find(name);
            Assert.That(obj,Is.Not.Null,"Missing "+name+"; active buttons: "+string.Join(",",Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Select(b=>b.name)));
            obj.GetComponent<Button>().onClick.Invoke();
        }
        private static void Capture(string name)
        {
            var canvas=GameObject.Find("Home UI").GetComponent<Canvas>();var view=GameObject.Find("Home Camera").GetComponent<Camera>();
            var mode=canvas.renderMode;var camera=canvas.worldCamera;float distance=canvas.planeDistance;var previous=RenderTexture.active;
            var target=new RenderTexture(Screen.width,Screen.height,24);var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            try {canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=view;canvas.planeDistance=1;view.targetTexture=target;Canvas.ForceUpdateCanvases();view.Render();RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();File.WriteAllBytes("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/"+name+".png",texture.EncodeToPNG());}
            finally {view.targetTexture=null;RenderTexture.active=previous;canvas.renderMode=mode;canvas.worldCamera=camera;canvas.planeDistance=distance;Object.Destroy(texture);target.Release();Object.Destroy(target);}
        }
        [UnityTearDown]public IEnumerator Leave(){if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}
