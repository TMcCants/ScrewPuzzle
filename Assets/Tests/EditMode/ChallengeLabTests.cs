using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ScrewPuzzle.Tests
{
    public sealed class ChallengeLabTests : WorkshopRunTestIsolation
    {
        [SetUp]public void ClearExperiment(){WorkshopRunSave.Clear(WorkshopExperiments.Challenge.Id);PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(WorkshopExperiments.Challenge.Id));}
        [Test]public void ExperimentIsSeparateFromNineteenLevels_AndPreservesExistingColorIds()
        {
            LevelTestPreferences.Fresh();Assert.That(WorkshopLevels.All.Count,Is.EqualTo(20));Assert.That(WorkshopLevels.Next("vintage-arcade-001").Id,Is.EqualTo("vintage-arcade-002"));Assert.That(WorkshopLevels.Next("vintage-arcade-002"),Is.Null);
            Assert.That(WorkshopLevelProgress.IsUnlocked(WorkshopExperiments.Challenge.Id),Is.False);
            foreach(var level in WorkshopLevels.All.Take(18))WorkshopLevelProgress.Complete(level.Id);
            int unlocked=PlayerPrefs.GetInt(WorkshopLevelProgress.UnlockKey),count=WorkshopLevelProgress.CompletedCount;
            Assert.That(WorkshopLevelProgress.IsUnlocked(WorkshopExperiments.Challenge.Id),Is.True);
            WorkshopLevelProgress.Complete(WorkshopExperiments.Challenge.Id);
            Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(count));Assert.That(PlayerPrefs.GetInt(WorkshopLevelProgress.UnlockKey),Is.EqualTo(unlocked));
            PlayerPrefs.SetString(WorkshopPlayerProfile.LastBoardKey,"vintage-arcade-001");
            WorkshopRunSave.Write(WorkshopExperiments.Challenge.Id,"prototype",new[]{0},0,"lab-attempt");
            Assert.That(PlayerPrefs.GetString(WorkshopPlayerProfile.LastBoardKey),Is.EqualTo("vintage-arcade-001"));
            CollectionAssert.AreEqual(new[]{0,1,2,3,4},new[]{(int)ScrewColorId.Red,(int)ScrewColorId.Blue,(int)ScrewColorId.Yellow,(int)ScrewColorId.Green,(int)ScrewColorId.Purple});
            Assert.That(WorkshopCollections.Levels(WorkshopCollections.VintageArcade).Count(),Is.EqualTo(2));
        }
        [Test]public void FortyFiveMovePlan_UsesFiveBalancedColorsAndSixtyFourBitState()
        {
            var layout=WorkshopChallengeLayout.ForLevel(26);Assert.That(layout.Colors.Length,Is.EqualTo(45));
            CollectionAssert.AreEqual(Enumerable.Repeat(9,5),Enumerable.Range(0,5).Select(c=>layout.Colors.Count(v=>v==c)));
            ulong mask=0;int next=2,peak=0;var trays=layout.Trays.Take(2).Select(c=>(int)c).ToArray();var counts=new int[2];var rack=new List<int>();
            System.Action<int> fill=t=>{if(++counts[t]==3){counts[t]=0;trays[t]=next<layout.Trays.Length?(int)layout.Trays[next++]:-1;}};
            foreach(int i in layout.Solution)
            {
                Assert.That((mask&(1UL<<i))==0,Is.True);
                foreach(int p in layout.CoversForScrew(i))Assert.That(mask&(7UL<<(p*3)),Is.EqualTo(7UL<<(p*3)));
                int color=layout.Colors[i],t=System.Array.IndexOf(trays,color);if(t<0)rack.Add(color);else fill(t);
                while(rack.Any(c=>trays.Contains(c))){int j=rack.FindIndex(c=>trays.Contains(c));color=rack[j];rack.RemoveAt(j);fill(System.Array.IndexOf(trays,color));}
                Assert.That(rack.Count,Is.LessThan(5));peak=Mathf.Max(peak,rack.Count);mask|=1UL<<i;
            }
            Assert.That(mask,Is.EqualTo((1UL<<45)-1));Assert.That(rack,Is.Empty);Assert.That(peak,Is.EqualTo(4));
        }
        [UnityTest]public IEnumerator Phone_ActualTapsBranchResumeWinAndReplay()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(WorkshopExperiments.Scene);yield return new EnterPlayMode();yield return Play();yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator Tablet_ActualTapsBranchResumeWinAndReplay()
        {WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(WorkshopExperiments.Scene);yield return new EnterPlayMode();yield return Play();yield return new ExitPlayMode();}
        private static IEnumerator Play()
        {
            yield return null;yield return null;PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);Time.timeScale=8;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();
            int completedBefore=WorkshopLevelProgress.CompletedCount,unlockedBefore=PlayerPrefs.GetInt(WorkshopLevelProgress.UnlockKey);
            Assert.That(input.TotalCount,Is.EqualTo(45));Assert.That(puzzle.TotalPlateCount,Is.EqualTo(15));
            var initial=input.Radio.GetComponentsInChildren<Radio3DScrew>().Where(s=>s.IsAccessible).ToArray();
            Assert.That(initial.Length,Is.EqualTo(15));Assert.That(initial.Select(s=>s.ColorId).Distinct().Count(),Is.EqualTo(5));
            var removed=new HashSet<string>();int peak=0;bool resumed=false;
            for(int move=0;move<45;move++)
            {
                Audit(removed);var screw=input.FindHint();Assert.That(screw,Is.Not.Null,"Move "+move+" rack="+puzzle.Rack.Count);
                Vector2 point=input.View.WorldToScreenPoint(screw.transform.position);Assert.That(point.x,Is.InRange(0f,(float)Screen.width));Assert.That(point.y,Is.InRange(0f,(float)Screen.height));
                input.BeginPointer(point);input.EndPointer(point);Assert.That(screw.IsRemoved,Is.True,screw.name);
                removed.Add(screw.name);yield return Settle(puzzle);Assert.That(puzzle.State,Is.Not.EqualTo(Radio3DPuzzle.PuzzleState.Lost));peak=Mathf.Max(peak,puzzle.Rack.Count);
                if(!resumed && puzzle.Rack.Count==4)
                {
                    string attempt=WorkshopRunSave.Read(WorkshopExperiments.Challenge.Id).attemptId;ThreeDBoardNavigation.OpenSelector();yield return null;yield return null;
                    Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.ArcadeSelector));
                    Assert.That(GameObject.Find("Start Challenge Lab").GetComponentInChildren<Text>().text,Does.StartWith("RESUME"));
                    Assert.That(ThreeDBoardNavigation.OpenLevel(WorkshopExperiments.Challenge.Id),Is.True);yield return null;yield return null;
                    input=Object.FindFirstObjectByType<Radio3DInteraction>();puzzle=input.GetComponent<Radio3DPuzzle>();
                    Assert.That(puzzle.RemovedCount,Is.EqualTo(move+1));Assert.That(puzzle.Rack.Count,Is.EqualTo(4));
                    Assert.That(WorkshopRunSave.Read(WorkshopExperiments.Challenge.Id).attemptId,Is.EqualTo(attempt));resumed=true;
                }
            }
            Assert.That(resumed,Is.True);Assert.That(peak,Is.EqualTo(4));Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));
            Assert.That(puzzle.Trays[2].IsOpen || puzzle.Trays[3].IsOpen,Is.False);Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            Assert.That(WorkshopLevels.All.Count,Is.EqualTo(20));Assert.That(GameObject.Find("Next Toy").GetComponentInChildren<Text>().text,Is.EqualTo("BACK TO HOME"));
            Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(completedBefore));Assert.That(PlayerPrefs.GetInt(WorkshopLevelProgress.UnlockKey),Is.EqualTo(unlockedBefore));
            GameObject.Find("Replay Toy").GetComponent<Button>().onClick.Invoke();yield return null;yield return null;
            Assert.That(Object.FindFirstObjectByType<Radio3DPuzzle>().RemovedCount,Is.Zero);Audit(new HashSet<string>());
        }
        [UnityTest]public IEnumerator EarlyPurpleStaysPurpleAcrossResume_AndTransfersIntoItsTray()
        {
            EditorSceneManager.OpenScene(WorkshopExperiments.Scene);yield return new EnterPlayMode();yield return null;Time.timeScale=8;
            var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();
            foreach(string name in new[]{"Front Speaker Panel 1","Left Access Panel 1"})
            {var screw=GameObject.Find(name).GetComponent<Radio3DScrew>();Assert.That(screw.ColorId,Is.EqualTo(ScrewColorId.Purple));Assert.That(puzzle.TryAdd(screw),Is.True);yield return Settle(puzzle);}
            CollectionAssert.AreEqual(new[]{ScrewColorId.Purple,ScrewColorId.Purple},puzzle.Rack);
            ThreeDBoardNavigation.OpenSelector();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(WorkshopExperiments.Challenge.Id);yield return null;yield return null;
            puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();CollectionAssert.AreEqual(new[]{ScrewColorId.Purple,ScrewColorId.Purple},puzzle.Rack);
            var input=puzzle.GetComponent<Radio3DInteraction>();
            while(!puzzle.Trays.Any(t=>t.IsOpen && t.HasColor && t.Color==ScrewColorId.Purple))
            {var screw=input.FindHint();Assert.That(screw,Is.Not.Null);Assert.That(puzzle.TryAdd(screw),Is.True);yield return Settle(puzzle);}
            Assert.That(puzzle.Rack.Contains(ScrewColorId.Purple),Is.False);Assert.That(puzzle.Trays.Single(t=>t.IsOpen && t.HasColor && t.Color==ScrewColorId.Purple).Count,Is.EqualTo(2));
            Assert.That(WorkshopLives.Count,Is.EqualTo(5));yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator FiveWaitingScrewsCostOneLife_AndRetryPreservesNormalSave()
        {
            EditorSceneManager.OpenScene(WorkshopExperiments.Scene);yield return new EnterPlayMode();yield return null;Time.timeScale=8;
            WorkshopRunSave.Write("vintage-arcade-001","normal-board",new[]{0},0,"normal-attempt");var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();
            foreach(string name in new[]{"Front Speaker Panel 1","Front Speaker Panel 2","Left Access Panel 0","Left Access Panel 1","Right Access Panel 1"})
            {Assert.That(puzzle.TryAdd(GameObject.Find(name).GetComponent<Radio3DScrew>()),Is.True,name);yield return Settle(puzzle);}
            Assert.That(puzzle.Rack.Count,Is.EqualTo(5));if(puzzle.State==Radio3DPuzzle.PuzzleState.Rescue)puzzle.DeclineRescue();Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Lost));Assert.That(WorkshopLives.Count,Is.EqualTo(4));
            Assert.That(puzzle.Retry(),Is.True);Assert.That(puzzle.RemovedCount,Is.Zero);Assert.That(WorkshopLives.Count,Is.EqualTo(4));
            Assert.That(WorkshopRunSave.Read("vintage-arcade-001").attemptId,Is.EqualTo("normal-attempt"));Audit(new HashSet<string>());yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator OptionalLabCard_ReceivesPointer_WithoutBecomingLevelTwenty()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.ArcadeSelector);
            yield return new EnterPlayMode();yield return null;yield return null;
            Assert.That(WorkshopCollections.Levels(WorkshopCollections.VintageArcade).Count(),Is.EqualTo(2));
            Object.FindFirstObjectByType<ScrollRect>().verticalNormalizedPosition=0;yield return null;Canvas.ForceUpdateCanvases();
            Assert.That(GameObject.Find("Start Challenge Lab").GetComponentInChildren<Text>().text,Is.EqualTo("TRY PROTOTYPE"));
            var button=GameObject.Find("Start Challenge Lab").GetComponent<Button>();var events=UnityEngine.EventSystems.EventSystem.current;
            var pointer=new UnityEngine.EventSystems.PointerEventData(events){position=RectTransformUtility.WorldToScreenPoint(null,button.transform.position)};
            var hits=new List<UnityEngine.EventSystems.RaycastResult>();events.RaycastAll(pointer,hits);Assert.That(hits,Is.Not.Empty);Assert.That(hits[0].gameObject,Is.EqualTo(button.gameObject));
            UnityEngine.EventSystems.ExecuteEvents.Execute(button.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
            yield return null;yield return null;Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(WorkshopExperiments.Scene));
            Assert.That(Application.CanStreamedLevelBeLoaded(WorkshopExperiments.Scene),Is.True);yield return new ExitPlayMode();
        }
        private static void Audit(HashSet<string> removed)
        {
            var layout=WorkshopChallengeLayout.ForLevel(26);var groups=ChallengeLab3DPrototypeBootstrap.Groups;
            for(int i=0;i<45;i++)
            {
                string name=groups[i/3]+" "+i%3;if(removed.Contains(name))continue;
                bool blocked=layout.CoversForScrew(i).Any(g=>Enumerable.Range(0,3).Any(j=>!removed.Contains(groups[g]+" "+j)));
                var screw=GameObject.Find(name).GetComponent<Radio3DScrew>();Assert.That(screw.IsAccessible,Is.EqualTo(!blocked),name+": "+screw.LockReason);
            }
        }
        [UnityTest]public IEnumerator CompactHud_SettingsHomeAndResumeWorkWithoutCoveringTheToy()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(WorkshopExperiments.Scene);
            yield return new EnterPlayMode();yield return null;yield return null;Time.timeScale=8;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();
            var layout=GameObject.Find("Portrait Layout").transform;
            Assert.That(layout.Find("Lives Badge").gameObject.activeSelf,Is.False);
            Assert.That(layout.Find("Boards").gameObject.activeSelf,Is.False);
            Assert.That(layout.Find("Sound"),Is.Null);Assert.That(layout.Find("Music"),Is.Null);
            Assert.That(GameObject.Find("Zoom Slider").GetComponent<Slider>().direction,Is.EqualTo(Slider.Direction.BottomToTop));
            for(int i=1;i<=4;i++)
            {
                var tray=(RectTransform)layout.Find("Tray "+i);
                Assert.That(tray.anchoredPosition.y,Is.GreaterThan(600));
                Assert.That(tray.rect.width*tray.localScale.x,Is.LessThan(200));
                Assert.That(tray.Find("Tray Interior/Tray Label").gameObject.activeSelf,Is.False);
            }
            Click(GameObject.Find("Open Play Settings"));yield return null;
            Assert.That(GameObject.Find("Play Settings"),Is.Not.Null);
            bool sound=FeedbackAudio.IsSoundEnabled,music=WorkshopMusic.IsEnabled;
            Click(GameObject.Find("Sound"));Click(GameObject.Find("Music"));yield return null;
            Assert.That(FeedbackAudio.IsSoundEnabled,Is.EqualTo(!sound));Assert.That(WorkshopMusic.IsEnabled,Is.EqualTo(!music));
            Click(GameObject.Find("Sound"));Click(GameObject.Find("Music"));Click(GameObject.Find("Close Settings"));yield return null;
            Assert.That(GameObject.Find("Play Settings"),Is.Null);
            var screw=input.FindHint();var point=input.View.WorldToScreenPoint(screw.transform.position);
            input.BeginPointer(point);input.EndPointer(point);Assert.That(screw.IsRemoved,Is.True);yield return Settle(puzzle);
            string attempt=WorkshopRunSave.Read(WorkshopExperiments.Challenge.Id).attemptId;
            Click(GameObject.Find("Back Home"));yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.Home));
            Assert.That(GameObject.Find("Lives Badge"),Is.Not.Null);
            Assert.That(WorkshopRunSave.Read(WorkshopExperiments.Challenge.Id).actions.Length,Is.EqualTo(1));
            Assert.That(ThreeDBoardNavigation.OpenLevel(WorkshopExperiments.Challenge.Id),Is.True);yield return null;yield return null;
            Assert.That(Object.FindFirstObjectByType<Radio3DPuzzle>().RemovedCount,Is.EqualTo(1));
            Assert.That(WorkshopRunSave.Read(WorkshopExperiments.Challenge.Id).attemptId,Is.EqualTo(attempt));
            yield return new ExitPlayMode();
        }
        private static void Click(GameObject button)
        {
            Canvas.ForceUpdateCanvases();var events=UnityEngine.EventSystems.EventSystem.current;
            var pointer=new UnityEngine.EventSystems.PointerEventData(events){position=RectTransformUtility.WorldToScreenPoint(null,button.transform.position)};
            var hits=new List<UnityEngine.EventSystems.RaycastResult>();events.RaycastAll(pointer,hits);
            Assert.That(hits,Is.Not.Empty);Assert.That(hits[0].gameObject,Is.EqualTo(button));
            UnityEngine.EventSystems.ExecuteEvents.Execute(button,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
        }
        [UnityTest]public IEnumerator DraggingRevealsAllFiveFaces_AndHiddenBackScrewsCannotBeTappedThroughTheCabinet()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(WorkshopExperiments.Scene);
            yield return new EnterPlayMode();yield return null;yield return null;
            // Create captured locals after EnterPlayMode's domain reload.
            yield return CheckOrbit();yield return new ExitPlayMode();
        }
        private static IEnumerator CheckOrbit()
        {
            Assert.That(ThreeDBoardNavigation.OpenLevel(WorkshopExperiments.Challenge.Id),Is.True);yield return null;yield return null;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();
            Assert.That(input!=null,Is.True,"Interaction exists");Assert.That(input.Radio!=null,Is.True,"Toy exists");
            var all=input.Radio.GetComponentsInChildren<Radio3DScrew>();
            foreach(var normal in new[]{Vector3.back,Vector3.left,Vector3.right,Vector3.forward,Vector3.up})
                Assert.That(all.Count(s=>Vector3.Dot(input.Radio.InverseTransformDirection(s.transform.up),normal)>.99f),Is.EqualTo(9));
            input.Radio.rotation=Quaternion.identity;Physics.SyncTransforms();
            var back=all.Single(s=>s.name==ChallengeLab3DPrototypeBootstrap.Groups[3]+" 0");
            Assert.That(input.PickVisibleScrew(input.View.WorldToScreenPoint(back.transform.position)),Is.Not.EqualTo(back));
            for(int face=0;face<5;face++)
            {
                input.Radio.rotation=Quaternion.identity;
                var start=new Vector2(Screen.width*.5f,Screen.height*.5f);
                Vector2 delta=face==0?Vector2.zero:face==1?new Vector2(Screen.width*.3f,0):face==2?new Vector2(-Screen.width*.3f,0):face==3?new Vector2(-Screen.width*.6f,0):new Vector2(0,-Screen.height*.3f);
                if(face>0){input.BeginPointer(start);input.MovePointer(start+delta);input.EndPointer(start+delta);}
                Physics.SyncTransforms();yield return null;
                var targets=all.Where(s=>s.name.StartsWith(ChallengeLab3DPrototypeBootstrap.Groups[face]+" ")).ToArray();
                Assert.That(targets.Count(s=>input.PickScrew(input.View.WorldToScreenPoint(s.transform.position))==s),Is.GreaterThanOrEqualTo(2),"Face "+face);
            }
            Assert.That(input.RemovedCount,Is.Zero,"Turning must never remove a screw");
            Assert.That(((RectTransform)GameObject.Find("Zoom Bar").transform).anchoredPosition.y,Is.LessThan(-500));

        }
        private static IEnumerator Settle(Radio3DPuzzle puzzle){float deadline=Time.realtimeSinceStartup+10;while(puzzle.IsBusy && Time.realtimeSinceStartup<deadline)yield return null;Assert.That(puzzle.IsBusy,Is.False);}
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}

