using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using UnityEngine;
using UnityEngine.Scripting;

namespace ScrewPuzzle
{
    public sealed class WorkshopAccountSession : MonoBehaviour
    {
        [Serializable]private sealed class Settings {public bool enabled;public string webClientId;}
        private static WorkshopAccountSession instance;
        internal static bool HasPendingRestoreRecovery=>instance!=null && instance.Restore!=null && instance.Restore.NeedsRecovery;
        internal static void NotifyRestoreRecoveryCompleted(){if(HasPendingRestoreRecovery)instance.Restore.RecoveryCompleted();}
        internal static readonly ConcurrentQueue<Action> MainThread=new ConcurrentQueue<Action>();
        public WorkshopAccountFlow Flow {get;private set;}
        public WorkshopInitialCloudBackup Cloud {get;private set;}
        public WorkshopCloudRestore Restore {get;private set;}
        public WorkshopAutomaticCloudSave Automatic {get;private set;}
        public WorkshopAccountDeletion Deletion {get;private set;}
        internal static bool HasDeletionLock=>instance!=null && instance.Deletion!=null && instance.Deletion.HoldsSaving;
        private float nextAutomaticCheck;
        public bool Supported {get;private set;}
        public static WorkshopAccountSession Instance
        {
            get
            {
                if(instance==null)
                {
                    instance=new GameObject("Optional Google Account").AddComponent<WorkshopAccountSession>();
                    DontDestroyOnLoad(instance.gameObject);
                    var asset=Resources.Load<TextAsset>("WorkshopAccount");
                    Settings config=null;try{if(asset!=null)config=JsonUtility.FromJson<Settings>(asset.text);}catch(ArgumentException){}
                    instance.Supported=Application.platform==RuntimePlatform.Android && !Application.isEditor && config!=null && config.enabled && !string.IsNullOrEmpty(config.webClientId);
                    instance.Flow=new WorkshopAccountFlow(new AndroidGoogleIdentity(config?.webClientId),new FirebaseAccountAuthentication(),()=>WorkshopLocalSaveBackup.CreateOnce());
                    var session=instance;
                    instance.Cloud=new WorkshopInitialCloudBackup(new WorkshopFirebaseInitialBackupStore(),()=>session.Flow.Account?.UserId,
                        ()=>WorkshopCloudBackupSafety.EffectiveOwner,()=>JsonUtility.ToJson(WorkshopLocalSaveBackup.Capture()),WorkshopCloudBackupSafety.Bind,WorkshopCloudBackupSafety.Protect);
                    instance.Automatic=new WorkshopAutomaticCloudSave(new WorkshopFirebaseAutomaticSaveStore(),()=>session.Flow.Account?.UserId,()=>WorkshopCloudBackupSafety.EffectiveOwner,
                        ()=>{PlayerPrefs.Save();return JsonUtility.ToJson(WorkshopLocalSaveBackup.Capture());},WorkshopRestoreCommit.IsFresh,ReadSyncState,WriteSyncState,WorkshopCloudBackupSafety.Bind,()=>PlayerPrefs.GetString(WorkshopRestoreCommit.RestoredKey));
                    instance.Restore=new WorkshopCloudRestore(new WorkshopFirebaseAutomaticSaveStore(),()=>session.Flow.Account?.UserId,
                        ()=>WorkshopCloudBackupSafety.EffectiveOwner,()=>WorkshopRestoreSnapshot.Fingerprint(WorkshopLocalSaveBackup.Capture()),WorkshopRestoreCommit.IsFresh,WorkshopRestoreCommit.Apply);
                    instance.Restore.AfterRestore=instance.Automatic.AcknowledgeRestore;
                    instance.Deletion=new WorkshopAccountDeletion(new WorkshopFirebaseDeletionRequestStore(),new WorkshopDeletionJournal(),()=>session.Flow.Account?.UserId,
                        ()=>WorkshopCloudBackupSafety.EffectiveOwner,()=>session.Flow.IsBusy || session.Cloud.IsBusy || session.Restore.IsBusy || session.Restore.NeedsRecovery || session.Automatic!=null && session.Automatic.IsBusy || WorkshopRestoreCommit.RecoveryBlocked,
                        uid=>session.ReauthenticateForDeletion(uid,config?.webClientId),WorkshopDeletionLocalData.Clear,uid=>session.SignOutAfterDeletion(uid));
                }
                return instance;
            }
        }
        internal static string SyncKey(string uid)=>"ScrewPuzzle.Cloud.Sync.v1."+WorkshopInitialCloudBackup.Digest(uid);
        private static WorkshopCloudSyncState ReadSyncState(string uid)
        {string data=PlayerPrefs.GetString(SyncKey(uid));return string.IsNullOrEmpty(data)?null:JsonUtility.FromJson<WorkshopCloudSyncState>(data)??throw new InvalidOperationException();}
        private static void WriteSyncState(string uid,WorkshopCloudSyncState state){if(state.pendingRevision>=0)WorkshopCloudBackupSafety.Reserve(uid);PlayerPrefs.SetString(SyncKey(uid),JsonUtility.ToJson(state));PlayerPrefs.Save();}
        public void RequestAutomaticSave(bool force=false)
        {if(Supported && Automatic!=null && !HasDeletionLock && !Flow.IsBusy && !Cloud.IsBusy && !Restore.IsBusy && !Restore.NeedsRecovery && !WorkshopRestoreCommit.RecoveryBlocked && (!Automatic.DeletionFor(Flow.Account?.UserId) || force))_ = Automatic.TickAsync(force);}
        private async Task ReauthenticateForDeletion(string uid,string clientId)
        {
            var user=FirebaseAuth.DefaultInstance.CurrentUser;
            if(user==null || user.UserId!=uid)throw new OperationCanceledException();
            string token=await new AndroidGoogleIdentity(clientId).GetIdTokenAsync(CancellationToken.None);
            using(var credential=GoogleAuthProvider.GetCredential(token,null))await user.ReauthenticateAsync(credential);
            if(FirebaseAuth.DefaultInstance.CurrentUser?.UserId!=uid)throw new OperationCanceledException();
            await user.TokenAsync(true);
        }
        private async Task SignOutAfterDeletion(string uid)
        {
            await Flow.InitializeAsync();
            if(Flow.Account!=null && Flow.Account.UserId!=uid)throw new OperationCanceledException();
            await Flow.DisconnectAsync();if(Flow.Account!=null)throw new InvalidOperationException();
        }
        private void Update()
        {
            while(MainThread.TryDequeue(out var action))action();
            if(!Supported || Automatic==null)return;
            if(Time.unscaledTime<nextAutomaticCheck)return;
            nextAutomaticCheck=Time.unscaledTime+5;
            if(!Flow.IsReady && !Flow.IsBusy)_ = Flow.InitializeAsync();
            RequestAutomaticSave();
        }
        private void OnApplicationPause(bool paused){if(paused)RequestAutomaticSave(true);}
        private void OnApplicationFocus(bool focused){if(focused)RequestAutomaticSave(true);}
        private void OnDestroy(){if(instance==this)instance=null;}
#if UNITY_EDITOR
        internal void ConfigureForTests(WorkshopAccountFlow flow,WorkshopInitialCloudBackup cloud,WorkshopCloudRestore restore=null,WorkshopAutomaticCloudSave automatic=null,WorkshopAccountDeletion deletion=null){Flow=flow;Cloud=cloud;if(restore!=null)Restore=restore;Automatic=automatic;Deletion=deletion;Supported=true;}
#endif
        private sealed class FirebaseAccountAuthentication:IWorkshopAccountAuthentication
        {
            private FirebaseAuth auth;
            public WorkshopAccountIdentity Current=>auth?.CurrentUser==null || auth.CurrentUser.IsAnonymous?null:new WorkshopAccountIdentity(auth.CurrentUser.UserId,auth.CurrentUser.DisplayName);
            public async Task InitializeAsync()
            {
                if(auth!=null)return;
                var dependency=await FirebaseApp.CheckAndFixDependenciesAsync();
                if(dependency!=DependencyStatus.Available)throw new InvalidOperationException("Firebase is unavailable.");
                auth=FirebaseAuth.DefaultInstance;
            }
            public async Task<WorkshopAccountIdentity> SignInAsync(string token)
            {
                using(var credential=GoogleAuthProvider.GetCredential(token,null))
                {
                    if(auth.CurrentUser!=null && auth.CurrentUser.IsAnonymous)await auth.CurrentUser.LinkWithCredentialAsync(credential);
                    else await auth.SignInWithCredentialAsync(credential);
                }
                return Current;
            }
            public void SignOut(){auth.SignOut();}
        }
        private sealed class AndroidGoogleIdentity:IWorkshopGoogleIdentity
        {
            private readonly string clientId;
            public AndroidGoogleIdentity(string clientId){this.clientId=clientId;}
            public async Task<string> GetIdTokenAsync(CancellationToken cancellation)
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                var result=new TaskCompletionSource<string>();
                using(var timeout=CancellationTokenSource.CreateLinkedTokenSource(cancellation))
                {
                    timeout.CancelAfter(TimeSpan.FromMinutes(2));
                    string request=Guid.NewGuid().ToString("N");
                    var callback=new GoogleCallback(result);
                    using(var registration=timeout.Token.Register(()=>MainThread.Enqueue(()=>{
                        try {using(var bridge=new AndroidJavaClass("com.lunyx.unscrewwonders.GoogleSignInBridge"))bridge.CallStatic("cancel",request);}
                        catch { /* Native cleanup must not leave the guest flow stuck. */ }
                        result.TrySetCanceled();
                    })))
                    {
                        using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                        using(var activity=unity.GetStatic<AndroidJavaObject>("currentActivity"))
                        using(var bridge=new AndroidJavaClass("com.lunyx.unscrewwonders.GoogleSignInBridge"))
                            bridge.CallStatic("begin",activity,clientId,request,callback);
                        string token=await result.Task;
                        GC.KeepAlive(callback);
                        return token;
                    }
                }
#else
                await Task.Yield();throw new PlatformNotSupportedException();
#endif
            }
            public async Task ClearSessionAsync()
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                var result=new TaskCompletionSource<string>();
                var callback=new GoogleCallback(result);
                using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using(var activity=unity.GetStatic<AndroidJavaObject>("currentActivity"))
                using(var bridge=new AndroidJavaClass("com.lunyx.unscrewwonders.GoogleSignInBridge"))bridge.CallStatic("clear",activity,callback);
                if(await Task.WhenAny(result.Task,Task.Delay(TimeSpan.FromSeconds(30)))!=result.Task)throw new TimeoutException();
                await result.Task;GC.KeepAlive(callback);
#else
                await Task.Yield();
#endif
            }
        }
        [Preserve]private sealed class GoogleCallback:AndroidJavaProxy
        {
            private readonly TaskCompletionSource<string> completion;
            public GoogleCallback(TaskCompletionSource<string> completion):base("com.lunyx.unscrewwonders.GoogleSignInBridge$Listener"){this.completion=completion;}
            [Preserve]public void onResult(string token,string error)
            {
                // Neither ID tokens nor native exception details enter logs or save files.
                MainThread.Enqueue(()=>{
                    if(error=="cancelled")completion.TrySetCanceled();
                    else if(!string.IsNullOrEmpty(error))completion.TrySetException(new InvalidOperationException("Google sign-in unavailable."));
                    else completion.TrySetResult(token);
                });
            }
        }
    }
}
