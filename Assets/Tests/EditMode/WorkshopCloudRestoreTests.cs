using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

namespace ScrewPuzzle.Tests
{
    internal static class RestoreFixture
    {
        internal static string Wallet(int coins=123,int tools=4)=>"{\"coins\":"+coins+",\"brooms\":"+tools+",\"magnets\":5,\"drills\":6,\"bonusPolicy\":2,\"levels\":[],\"wins\":[],\"gifts\":[],\"uses\":[\"stock-grant:Broom:original\"],\"drillGifts\":[],\"replayVariations\":[]}";
        internal static WorkshopLocalSaveBackup.Snapshot Save()=>new WorkshopLocalSaveBackup.Snapshot {createdUtc=DateTime.UtcNow.ToString("O"),entries=new List<WorkshopLocalSaveBackup.Entry> {
            new WorkshopLocalSaveBackup.Entry {key=WorkshopEconomy.Key,text=Wallet()},
            new WorkshopLocalSaveBackup.Entry {key=WorkshopLevelProgress.CompletionKey("toy-shop-001"),isInteger=true,number=1}
        }};
        internal static string Payload()=>JsonUtility.ToJson(Save());
        internal static WorkshopCloudRestoreProof Proof(string uid="alice",string payload=null){payload=payload??Payload();return new WorkshopCloudRestoreProof(uid,payload,WorkshopInitialCloudBackup.Digest(payload),new DateTime(2026,12,6,12,0,0,DateTimeKind.Utc));}
    }
    public sealed class WorkshopCloudRestoreFlowTests
    {
        private sealed class Store:IWorkshopCloudRestoreStore
        {
            public int calls;public Func<Task<WorkshopCloudRestoreProof>> read=()=>Task.FromResult(RestoreFixture.Proof());
            public Task<WorkshopCloudRestoreProof> ReadAsync(string uid){calls++;return read();}
        }
        private Store store;private WorkshopCloudRestore flow;private string user,owner,local;private bool fresh;private int commits;
        [SetUp]public void Prepare()
        {store=new Store();user="alice";owner="";local="fresh";fresh=true;commits=0;flow=new WorkshopCloudRestore(store,()=>user,()=>owner,()=>local,()=>fresh,(u,p,d,l)=>{Assert.That(u,Is.EqualTo("alice"));Assert.That(l,Is.EqualTo("fresh"));commits++;});}
        [Test]public async Task ReviewDoesNotRestoreUntilExplicitConfirmation()
        {await flow.CheckAsync();Assert.That(flow.CanConfirm,Is.True);Assert.That(commits,Is.Zero);Assert.That(flow.Message,Does.Contain("Coins: 123"));Assert.That(flow.Message,Does.Contain("Later play is not included"));flow.Confirm();Assert.That(commits,Is.EqualTo(1));Assert.That(flow.Restored,Is.True);}
        [Test]public async Task RepeatedConfirmationCannotReplenishCoinsOrTools()
        {await flow.CheckAsync();flow.Confirm();flow.Confirm();await flow.CheckAsync();flow.Confirm();Assert.That(commits,Is.EqualTo(1));}
        [Test]public async Task ExistingProgressIsProtectedEvenForTheSameAccount()
        {owner="alice";fresh=false;await flow.CheckAsync();Assert.That(store.calls,Is.Zero);Assert.That(commits,Is.Zero);Assert.That(flow.Message,Does.Contain("existing progress"));}
        [Test]public async Task DifferentAccountCannotReadOrRestoreBoundLocalProgress()
        {owner="bob";await flow.CheckAsync();Assert.That(store.calls,Is.Zero);Assert.That(flow.CanConfirm,Is.False);}
        [Test]public async Task GuestCannotReadCloudOrRestore()
        {user=null;await flow.CheckAsync();Assert.That(store.calls,Is.Zero);Assert.That(flow.CanConfirm,Is.False);}
        [Test]public async Task MissingBackupLeavesDeviceUnchanged()
        {store.read=()=>Task.FromResult<WorkshopCloudRestoreProof>(null);await flow.CheckAsync();Assert.That(flow.Message,Does.Contain("No saved game"));Assert.That(commits,Is.Zero);}
        [Test]public async Task OfflineAndDeniedReadsNeverEnableRestore()
        {foreach(Exception error in new Exception[]{new IOException(),new WorkshopCloudAccessException()}){store.read=()=>Task.FromException<WorkshopCloudRestoreProof>(error);await flow.CheckAsync();Assert.That(flow.CanConfirm,Is.False);Assert.That(commits,Is.Zero);}}
        [Test]public async Task AnotherUsersProofIsRejected()
        {store.read=()=>Task.FromResult(RestoreFixture.Proof("bob"));await flow.CheckAsync();Assert.That(flow.CanConfirm,Is.False);}
        [Test]public async Task DamagedDigestIsRejected()
        {store.read=()=>Task.FromResult(new WorkshopCloudRestoreProof("alice",RestoreFixture.Payload(),"bad",DateTime.UtcNow));await flow.CheckAsync();Assert.That(flow.CanConfirm,Is.False);}
        [Test]public async Task UnsupportedPayloadIsRejectedBeforeConfirmation()
        {store.read=()=>Task.FromResult(RestoreFixture.Proof("alice","{\"version\":99}"));await flow.CheckAsync();Assert.That(flow.CanConfirm,Is.False);}
        [Test]public async Task AccountChangeWhileReadingCannotExposeOrRestoreTheBackup()
        {var pending=new TaskCompletionSource<WorkshopCloudRestoreProof>();store.read=()=>pending.Task;var check=flow.CheckAsync();user="bob";pending.SetResult(RestoreFixture.Proof());await check;Assert.That(flow.CanConfirm,Is.False);Assert.That(flow.StatusFor("bob"),Does.Not.Contain("Coins: 123"));}
        [Test]public async Task LocalPlayWhileReadingInvalidatesTheReview()
        {var pending=new TaskCompletionSource<WorkshopCloudRestoreProof>();store.read=()=>pending.Task;var check=flow.CheckAsync();local="new game";pending.SetResult(RestoreFixture.Proof());await check;Assert.That(flow.CanConfirm,Is.False);Assert.That(commits,Is.Zero);}
        [Test]public async Task LocalChangeAfterReviewBlocksTheCommit()
        {await flow.CheckAsync();local="spent coins";flow.Confirm();Assert.That(commits,Is.Zero);Assert.That(flow.CanConfirm,Is.False);}
        [Test]public async Task AccountChangeAfterReviewBlocksTheCommit()
        {await flow.CheckAsync();user="bob";flow.Confirm();Assert.That(commits,Is.Zero);}
        [Test]public async Task CancelLeavesNoRestorablePendingChoice()
        {await flow.CheckAsync();flow.Cancel();flow.Confirm();Assert.That(commits,Is.Zero);Assert.That(flow.CanConfirm,Is.False);}
        [Test]public async Task CancellingPendingReadDiscardsLateResults()
        {var pending=new TaskCompletionSource<WorkshopCloudRestoreProof>();store.read=()=>pending.Task;var check=flow.CheckAsync();flow.Cancel();pending.SetResult(RestoreFixture.Proof());await check;Assert.That(flow.CanConfirm,Is.False);Assert.That(flow.Message,Does.Contain("cancelled"));}
        [Test]public async Task DoubleCheckTapIssuesOneRead()
        {var pending=new TaskCompletionSource<WorkshopCloudRestoreProof>();store.read=()=>pending.Task;var check=flow.CheckAsync();await flow.CheckAsync();Assert.That(store.calls,Is.EqualTo(1));pending.SetResult(RestoreFixture.Proof());await check;}
    }
    public sealed class WorkshopRestoreStorageTests
    {
        [Serializable]private sealed class JournalView {public string before;}
        private string directory;
        private static readonly string[] Metadata={WorkshopRestoreCommit.EligibilityKey,WorkshopRestoreCommit.BaselineKey,WorkshopRestoreCommit.RestoredKey,WorkshopCloudBackupSafety.OwnerKey,WorkshopCloudBackupSafety.PendingOwnerKey};
        [SetUp]public void Prepare()
        {
            directory=Path.Combine(Path.GetTempPath(),"UnscrewRestore-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(directory);
            WorkshopRestoreCommit.TestDirectory=directory;WorkshopRestoreCommit.TestCheckpoint=null;WorkshopRestoreCommit.Recover();Clear();
        }
        [TearDown]public void Clean()
        {
            WorkshopRestoreCommit.TestCheckpoint=null;
            if(File.Exists(Path.Combine(directory,"pending.json")))File.Delete(Path.Combine(directory,"pending.json"));
            WorkshopRestoreCommit.Recover();Clear();WorkshopRestoreCommit.TestDirectory=null;
            foreach(string file in Directory.GetFiles(directory))File.Delete(file);Directory.Delete(directory);
        }
        private static void Clear(){foreach(var key in WorkshopLocalSaveBackup.KnownKeys().Keys.Concat(Metadata))PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
        private static void Fresh()
        {
            Assert.That(WorkshopRestoreCommit.BeginStartup(),Is.True);
            WorkshopEconomy.Ensure();_ = WorkshopLives.Count;WorkshopRestoreCommit.FinishStartup();Assert.That(WorkshopRestoreCommit.IsFresh(),Is.True);
        }
        private static void Apply(string payload=null)
        {payload=payload??RestoreFixture.Payload();WorkshopRestoreCommit.Apply("alice",payload,WorkshopInitialCloudBackup.Digest(payload),WorkshopRestoreSnapshot.Fingerprint(WorkshopLocalSaveBackup.Capture()));}
        [Test]public void WalletAndReceiptsReplaceDefaultsWithoutAdding()
        {
            Fresh();PlayerPrefs.SetString("unrelated-preference","keep");Apply();
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(123));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(4));
            Assert.That(WorkshopEconomy.GrantTools(WorkshopBooster.Broom,1,"original"),Is.True);Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(4));
            Assert.That(PlayerPrefs.GetString("unrelated-preference"),Is.EqualTo("keep"));PlayerPrefs.DeleteKey("unrelated-preference");
            Assert.That(WorkshopCloudBackupSafety.Owner,Is.EqualTo("alice"));Assert.That(WorkshopRestoreCommit.IsFresh(),Is.False);
            Assert.That(WorkshopLevelProgress.IsCompleted("toy-shop-001"),Is.True);
        }
        [Test]public void FreshInstallGrantCannotRunAfterRestore()
        {Fresh();Apply();WorkshopTestCoins.EnsureInitialGrant();Assert.That(WorkshopEconomy.Coins,Is.EqualTo(123));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(4));}
        [Test]public void SpentInventoryCannotBeReplenishedByRepeatingRestoreOrRecovery()
        {Fresh();Apply();WorkshopEconomy.SpendCoins(20,"after-restore");WorkshopEconomy.ConsumeTool(WorkshopBooster.Broom,"after-restore");Assert.Throws<IOException>(()=>Apply());WorkshopRestoreCommit.Recover();Assert.That(WorkshopEconomy.Coins,Is.EqualTo(103));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(3));}
        [Test]public void ExistingUnmarkedInstallCannotBeMistakenForAFreshPhone()
        {PlayerPrefs.SetString(WorkshopEconomy.Key,RestoreFixture.Wallet(999));Assert.That(WorkshopRestoreCommit.BeginStartup(),Is.True);WorkshopRestoreCommit.FinishStartup();Assert.That(WorkshopRestoreCommit.IsFresh(),Is.False);Assert.Throws<IOException>(()=>Apply());Assert.That(WorkshopEconomy.Coins,Is.EqualTo(999));}
        [Test]public void PlayingAfterFreshBaselineBlocksAnOlderRestore()
        {Fresh();WorkshopLevelProgress.Complete("toy-shop-001");Assert.That(WorkshopRestoreCommit.IsFresh(),Is.False);Assert.Throws<IOException>(()=>Apply());}
        [Test]public void SpendingAfterBaselineBlocksRestoreEvenWithoutCompletingABoard()
        {Fresh();WorkshopEconomy.GrantTools(WorkshopBooster.Broom,1,"newer");Assert.Throws<IOException>(()=>Apply());Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(1));}
        [Test]public void CosmeticChangesDoNotPreventRestoringOnAnOtherwiseFreshDevice()
        {Fresh();WorkshopPlayerProfile.SaveName("New name");PlayerPrefs.SetString(WorkshopProfileIcons.SelectionKey,"starter");Assert.That(WorkshopRestoreCommit.IsFresh(),Is.True);Apply();}
        [Test]public void DifferentOwnerCannotReplaceEvenFreshDefaults()
        {Fresh();WorkshopCloudBackupSafety.Bind("bob");Assert.Throws<IOException>(()=>Apply());Assert.That(WorkshopCloudBackupSafety.Owner,Is.EqualTo("bob"));}
        [TestCase("staged")][TestCase("entry")][TestCase("saved")]
        public void InterruptedCommitFinishesBeforeGameplayAndCannotDuplicate(string point)
        {
            Fresh();bool thrown=false;WorkshopRestoreCommit.TestCheckpoint=name=>{if(name==point && !thrown){thrown=true;throw new IOException("Simulated interruption");}};
            Assert.Throws<IOException>(()=>Apply());Assert.That(WorkshopRestoreCommit.RecoveryBlocked,Is.True);Assert.That(File.Exists(Path.Combine(directory,"pending.json")),Is.True);
            WorkshopRestoreCommit.TestCheckpoint=null;Assert.That(WorkshopRestoreCommit.BeginStartup(),Is.True);
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(123));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(4));
            Assert.That(WorkshopRestoreCommit.RecoveryBlocked,Is.False);Assert.That(File.Exists(Path.Combine(directory,"pending.json")),Is.False);
            WorkshopEconomy.SpendCoins(23,"later");WorkshopRestoreCommit.Recover();Assert.That(WorkshopEconomy.Coins,Is.EqualTo(100));
        }
        [Test]public void CorruptPendingJournalBlocksStartupWithoutTouchingWallet()
        {Fresh();string wallet=PlayerPrefs.GetString(WorkshopEconomy.Key);File.WriteAllText(Path.Combine(directory,"pending.json"),"{}");Assert.That(WorkshopRestoreCommit.BeginStartup(),Is.False);Assert.That(WorkshopRestoreCommit.RecoveryBlocked,Is.True);Assert.That(PlayerPrefs.GetString(WorkshopEconomy.Key),Is.EqualTo(wallet));}
        [Test]public void SafetyCopyExistsBeforeAnyPreferenceReplacement()
        {Fresh();WorkshopRestoreCommit.TestCheckpoint=name=>{if(name!="staged")return;var journal=JsonUtility.FromJson<JournalView>(File.ReadAllText(Path.Combine(directory,"pending.json")));string before=journal.before;string path=Path.Combine(Application.persistentDataPath,"CloudBackupSafety","initial-"+WorkshopInitialCloudBackup.Digest(before)+".json");Assert.That(File.ReadAllText(path),Is.EqualTo(before));Assert.That(WorkshopEconomy.Coins,Is.Zero);};Apply();}
        [Test]public void ChallengeAttemptAndPurchaseRecordsAreIncludedInTheSaveWhitelist()
        {Assert.That(WorkshopLocalSaveBackup.KnownKeys().ContainsKey(WorkshopBonusJournal.Key(WorkshopExperiments.Challenge.Id)),Is.True);Assert.That(WorkshopLocalSaveBackup.KnownKeys().ContainsKey(WorkshopAttemptBonuses.Key(WorkshopExperiments.Challenge.Id)),Is.True);}
        [Test]public void UnknownKeysAreRejectedBeforeChangingAnyPreferences()
        {Fresh();var save=RestoreFixture.Save();save.entries.Add(new WorkshopLocalSaveBackup.Entry {key="arbitrary-auth-token",text="bad"});string before=PlayerPrefs.GetString(WorkshopEconomy.Key);Assert.Throws<IOException>(()=>Apply(JsonUtility.ToJson(save)));Assert.That(PlayerPrefs.GetString(WorkshopEconomy.Key),Is.EqualTo(before));Assert.That(File.Exists(Path.Combine(directory,"pending.json")),Is.False);}
        [Test]public void DuplicatePreferenceKeysAreRejected()
        {var save=RestoreFixture.Save();save.entries.Add(save.entries[0]);Assert.Throws<IOException>(()=>WorkshopRestoreSnapshot.Parse(JsonUtility.ToJson(save)));}
        [Test]public void WrongPreferenceTypesAreRejected()
        {var save=RestoreFixture.Save();save.entries[0].isInteger=true;Assert.Throws<IOException>(()=>WorkshopRestoreSnapshot.Parse(JsonUtility.ToJson(save)));}
        [TestCase("{}")][TestCase("null")][TestCase("{\"version\":2,\"createdUtc\":\"bad\",\"entries\":[]}")]
        public void MissingOrUnsupportedEnvelopeIsRejected(string payload){Assert.Throws<IOException>(()=>WorkshopRestoreSnapshot.Parse(payload));}
        [Test]public void MissingEconomyCannotGrantFreshWalletDefaults()
        {var save=RestoreFixture.Save();save.entries.RemoveAt(0);Assert.Throws<IOException>(()=>WorkshopRestoreSnapshot.Parse(JsonUtility.ToJson(save)));}
        [Test]public void NegativeBalancesAndLegacyInventoryMigrationAreRejected()
        {foreach(string wallet in new[]{RestoreFixture.Wallet(-1),RestoreFixture.Wallet().Replace("\"bonusPolicy\":2","\"bonusPolicy\":1")}){var save=RestoreFixture.Save();save.entries[0].text=wallet;Assert.Throws<IOException>(()=>WorkshopRestoreSnapshot.Parse(JsonUtility.ToJson(save)));}}
        [Test]public void InvalidNestedJsonAndTrailingOrDuplicateFieldsAreRejected()
        {
            var valid=RestoreFixture.Payload();Assert.Throws<IOException>(()=>WorkshopRestoreSnapshot.Parse(valid+" garbage"));
            Assert.Throws<IOException>(()=>WorkshopRestoreSnapshot.Parse(valid.Replace("\"version\":1","\"version\":1,\"version\":1")));
            var save=RestoreFixture.Save();save.entries[0].text="{broken}";Assert.Throws<IOException>(()=>WorkshopRestoreSnapshot.Parse(JsonUtility.ToJson(save)));
        }
        [Test]public void WrongDigestCannotStageARestore()
        {Fresh();Assert.Throws<IOException>(()=>WorkshopRestoreCommit.Apply("alice",RestoreFixture.Payload(),"bad",WorkshopRestoreSnapshot.Fingerprint(WorkshopLocalSaveBackup.Capture())));Assert.That(File.Exists(Path.Combine(directory,"pending.json")),Is.False);}
        [Test]public void InterruptedCoinPurchaseRefundsOnceAfterRestoringItsReceiptBundle()
        {
            Fresh();PlayerPrefs.SetString(WorkshopEconomy.Key,RestoreFixture.Wallet(100));
            WorkshopEconomy.SpendCoins(20,"pending-purchase");
            WorkshopBonusJournal.Prepare("toy-shop-001",new WorkshopBonusJournal.Purchase {attempt="old-attempt",transaction="pending-purchase",product=0,payment=1,price=20,actionIndex=0});
            string payload=JsonUtility.ToJson(WorkshopLocalSaveBackup.Capture());Clear();Fresh();Apply(payload);
            WorkshopEconomy.Ensure();WorkshopEconomy.Ensure();
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(100));Assert.That(PlayerPrefs.HasKey(WorkshopBonusJournal.Key("toy-shop-001")),Is.False);
        }
        [Test]public void InterruptedToolPurchaseReturnsTheConsumedToolOnlyOnce()
        {
            Fresh();PlayerPrefs.SetString(WorkshopEconomy.Key,RestoreFixture.Wallet(100,4));
            string transaction=WorkshopAttemptBonuses.UseKey("toy-shop-001","old-attempt","pending-tool");
            WorkshopEconomy.ConsumeTool(WorkshopBooster.Broom,transaction);
            WorkshopBonusJournal.Prepare("toy-shop-001",new WorkshopBonusJournal.Purchase {attempt="old-attempt",transaction="pending-tool",product=0,payment=0,inventory=true,actionIndex=0});
            string payload=JsonUtility.ToJson(WorkshopLocalSaveBackup.Capture());Clear();Fresh();Apply(payload);
            WorkshopEconomy.Ensure();WorkshopEconomy.Ensure();
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(4));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(100));
        }
        [Test]public void PreviouslyPaidWinReceiptCannotPayTheSameWinAgainAfterRestore()
        {
            Fresh();WorkshopEconomy.RewardWin("toy-shop-001","original-win");WorkshopLevelProgress.Complete("toy-shop-001");
            string payload=JsonUtility.ToJson(WorkshopLocalSaveBackup.Capture());int coins=WorkshopEconomy.Coins;Clear();Fresh();Apply(payload);
            Assert.That(WorkshopEconomy.RewardWin("toy-shop-001","original-win"),Is.Zero);Assert.That(WorkshopEconomy.Coins,Is.EqualTo(coins));
        }
        [TestCase(false)][TestCase(true)]public void ApprovedShopBundleDeliversOnceWithOrWithoutPriorDeliveryProof(bool alreadyGranted)
        {
            Fresh();PlayerPrefs.SetString(WorkshopEconomy.Key,RestoreFixture.Wallet(100,4));string id=Guid.NewGuid().ToString("N");
            if(alreadyGranted)WorkshopEconomy.GrantBonusPackage(id);
            PlayerPrefs.SetString(WorkshopBonusShop.Key,JsonUtility.ToJson(new WorkshopBonusShop.Purchase {id=id,product=WorkshopBonusShop.ProductId,testOnly=true,state=WorkshopBonusShop.State.Approved}));
            string payload=JsonUtility.ToJson(WorkshopLocalSaveBackup.Capture());Clear();Fresh();Apply(payload);
            WorkshopEconomy.Ensure();WorkshopEconomy.Ensure();
            Assert.That(WorkshopBonusShop.Current.state,Is.EqualTo(WorkshopBonusShop.State.Delivered));
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(9));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Magnet),Is.EqualTo(10));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(11));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(100));
        }
        [Test]public void PendingOwnershipBlocksDifferentAccountBindingAndRestoration()
        {
            Fresh();WorkshopCloudBackupSafety.Reserve("alice");Assert.That(WorkshopCloudBackupSafety.Owner,Is.Empty);Assert.That(WorkshopCloudBackupSafety.EffectiveOwner,Is.EqualTo("alice"));
            Assert.Throws<IOException>(()=>WorkshopCloudBackupSafety.Reserve("bob"));Assert.Throws<IOException>(()=>WorkshopCloudBackupSafety.Bind("bob"));
            string payload=RestoreFixture.Payload();Assert.Throws<IOException>(()=>WorkshopRestoreCommit.Apply("bob",payload,WorkshopInitialCloudBackup.Digest(payload),WorkshopRestoreSnapshot.Fingerprint(WorkshopLocalSaveBackup.Capture())));
            Assert.That(WorkshopEconomy.Coins,Is.Zero);
        }
        [Test]public void VerifiedBindingClearsReservationAndMetadataNeverEntersGameSnapshots()
        {
            Fresh();WorkshopCloudBackupSafety.Reserve("alice");Assert.That(WorkshopLocalSaveBackup.Capture().entries.Any(e=>e.key==WorkshopCloudBackupSafety.PendingOwnerKey),Is.False);
            WorkshopCloudBackupSafety.Bind("alice");Assert.That(WorkshopCloudBackupSafety.Owner,Is.EqualTo("alice"));Assert.That(PlayerPrefs.HasKey(WorkshopCloudBackupSafety.PendingOwnerKey),Is.False);
        }
    }
}



