using System.Collections;
using System.Linq;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ScrewPuzzle.Tests
{
    public sealed class GumballTests : WorkshopRunTestIsolation
    {
        private sealed class State
        {
            public int mask, next=2;
            public int[] colors={0,1}, counts=new int[2], rack=new int[3];
            public State Copy() => new State { mask=mask,next=next,colors=(int[])colors.Clone(),counts=(int[])counts.Clone(),rack=(int[])rack.Clone() };
        }
        private static void Fill(State s,int tray)
        {
            if(++s.counts[tray]!=3)return;
            s.counts[tray]=0;
            s.colors[tray]=s.next<GumballScrewLayout.Trays.Length?(int)GumballScrewLayout.Trays[s.next++]:-1;
        }
        private static bool Take(State s,int i,int capacity)
        {
            int cover=GumballScrewLayout.Covers[i/3];
            if((s.mask&(1<<i))!=0 || (cover>=0 && ((s.mask>>(cover*3))&7)!=7))return false;
            int c=GumballScrewLayout.Colors[i];
            int tray=System.Array.IndexOf(s.colors,c);
            if(tray<0 && s.rack[0]+s.rack[1]+s.rack[2]>=capacity)return false;
            s.mask|=1<<i;
            if(tray<0)s.rack[c]++; else Fill(s,tray);
            bool moved;
            do
            {
                moved=false;
                for(int color=0;color<3;color++)
                {
                    tray=System.Array.IndexOf(s.colors,color);
                    if(tray<0 || s.rack[color]==0)continue;
                    s.rack[color]--; Fill(s,tray); moved=true; break;
                }
            }while(moved);
            return true;
        }
        private static bool Audit(int capacity,bool requireNoDeadEnds)
        {
            bool won=false;
            var queue=new Queue<State>(); queue.Enqueue(new State());
            var seen=new HashSet<string>();
            while(queue.Count>0)
            {
                var s=queue.Dequeue();
                string key=s.mask+":"+s.next+":"+string.Join(",",s.colors)+":"+string.Join(",",s.counts)+":"+string.Join(",",s.rack);
                if(!seen.Add(key))continue;
                if(s.mask==(1<<GumballScrewLayout.Colors.Length)-1)
                {
                    CollectionAssert.AreEqual(new[]{0,0,0},s.rack);
                    CollectionAssert.AreEqual(new[]{0,0},s.counts); won=true; continue;
                }
                int moves=0;
                for(int i=0;i<GumballScrewLayout.Colors.Length;i++) { var next=s.Copy(); if(Take(next,i,capacity)) {queue.Enqueue(next);moves++;} }
                if(requireNoDeadEnds)Assert.That(moves,Is.GreaterThan(0),key);
            }
            return won;
        }
        [Test] public void ReferenceAssemblyRoute_RequiresFourRackSpaces_AndTwoFreeTrays()
        {
            Assert.That(Audit(3,false),Is.False);
            Assert.That(Audit(4,false),Is.True);
            Assert.That(Audit(Radio3DPuzzle.RackCapacity,false),Is.True);
        }

        [UnityTest] public IEnumerator NaturalDoor_RequiresFourRackSpaces_AndEarlyBaseMovesCanFillRack()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return NaturalDoor_RequiresFourRackSpaces_AndEarlyBaseMovesCanFillRackFlow();yield return new ExitPlayMode();
        }
        private static IEnumerator NaturalDoor_RequiresFourRackSpaces_AndEarlyBaseMovesCanFillRackFlow()
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);PlayerPrefs.DeleteKey(WorkshopLives.Key);WorkshopRunSave.Write("toy-shop-006","legacy-rebuild",new int[0],0,"legacy");
            Assert.That(ThreeDBoardNavigation.OpenLevel("toy-shop-006"),Is.True);yield return null;yield return null;Time.timeScale=12;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();input.ResetExperiment();var puzzle=input.GetComponent<Radio3DPuzzle>();
            foreach(var screw in input.Radio.GetComponentsInChildren<Radio3DScrew>())
                if(screw.name.StartsWith("Coin Door ") || screw.name.StartsWith("Base "))Assert.That(screw.IsAccessible,Is.True,screw.name);
            for(int i=0;i<18;i++)Assert.That(GameObject.Find("Globe "+i).GetComponent<Radio3DScrew>().IsAccessible,Is.True);
            for(int i=0;i<=System.Array.FindLastIndex(Gumball3DPrototypeBootstrap.Solution,name=>name.StartsWith("Coin Door "));i++)yield return Take(puzzle,Gumball3DPrototypeBootstrap.Solution[i]);
            Assert.That(puzzle.Rack.Count,Is.EqualTo(4));Assert.That(puzzle.ReleasedPlateCount,Is.EqualTo(1));
            for(int i=0;i<6;i++)Assert.That(GameObject.Find("Globe "+i).GetComponent<Radio3DScrew>().IsAccessible,Is.True);
            input.ResetExperiment();var risky=input.Radio.GetComponentsInChildren<Radio3DScrew>().Where(s=>s.name.StartsWith("Base ") && s.IsAccessible && !puzzle.HasMatchingTray(s.ColorId)).Take(5).ToArray();Assert.That(risky.Length,Is.EqualTo(5));foreach(var screw in risky)yield return Take(puzzle,screw.name);
            if(puzzle.State==Radio3DPuzzle.PuzzleState.Rescue)puzzle.DeclineRescue();
            Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Lost));Assert.That(WorkshopLives.Count,Is.EqualTo(4));
            var remaining=input.Radio.GetComponentsInChildren<Radio3DScrew>().First(s=>s.name.StartsWith("Base ") && !s.IsRemoved);Assert.That(remaining.IsAccessible,Is.True);
            Assert.That(puzzle.TryAdd(remaining),Is.False);Assert.That(remaining.IsRemoved,Is.False);
            input.ResetExperiment();Assert.That(puzzle.Rack.Count,Is.Zero);
        }
        private static IEnumerator Take(Radio3DPuzzle puzzle,string name)
        {
            var screw=GameObject.Find(name).GetComponent<Radio3DScrew>();
            Assert.That(puzzle.TryAdd(screw),Is.True,name+": "+screw.LockReason);
            float deadline=Time.realtimeSinceStartup+10;
            while(puzzle.IsBusy && Time.realtimeSinceStartup<deadline)yield return null;
            Assert.That(puzzle.IsBusy,Is.False);
        }
        [UnityTest] public IEnumerator Shop_Resume_AndCompletePhysicalDisassembly()
        {
            PlayerPrefs.DeleteKey(ThreeDBoardProgress.Key(ThreeDBoardProgress.Gumball));
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Selector);
            yield return new EnterPlayMode(); yield return null;Time.timeScale=12;
            Assert.That(GameObject.Find("Gumball Machine Preview").GetComponent<RawImage>().texture, Is.Not.Null);
            WorkshopRunSave.Clear("toy-shop-006");PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey("toy-shop-006"));
            GameObject.Find("Play Gumball Machine").GetComponent<Button>().onClick.Invoke();
            yield return null; yield return null;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();
            var puzzle=input.GetComponent<Radio3DPuzzle>();
            Assert.That(input.TotalCount,Is.EqualTo(78));
            Assert.That(puzzle.TotalPlateCount,Is.EqualTo(9));
            Physics.SyncTransforms();
            for(int i=0;i<3;i++)
            {
                var doorScrew=GameObject.Find("Coin Door "+i).GetComponent<Radio3DScrew>();
                Assert.That(input.PickTapScrew(input.View.WorldToScreenPoint(doorScrew.transform.position)),
                    Is.SameAs(doorScrew),"Starting view must allow door taps without a hint");
            }
            var glass=GameObject.Find("Clear Globe").GetComponent<Renderer>().sharedMaterial;
            Assert.That(glass.shader,Is.SameAs(Resources.Load<Shader>("Art/Workshop/GumballGlass")));
            Assert.That(glass.shader.isSupported,Is.True);
            for(int step=0;step<input.TotalCount;step++)
            {
                var screw=input.FindHint(); Assert.That(screw,Is.Not.Null,"Move "+step);
                Vector2 point=input.View.WorldToScreenPoint(screw.transform.position);
                Assert.That(point.x, Is.InRange(0f,(float)Screen.width));
                Assert.That(point.y, Is.InRange(0f,(float)Screen.height));
                var hits=new List<UnityEngine.EventSystems.RaycastResult>();
                UnityEngine.EventSystems.EventSystem.current.RaycastAll(
                    new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current){position=point},hits);
                Assert.That(hits,Is.Empty,"UI covers "+screw.name);
                input.BeginPointer(point); input.EndPointer(point);
                Assert.That(screw.IsRemoved,Is.True,"Tap "+screw.name);
                float deadline=Time.realtimeSinceStartup+10;
                while(puzzle.IsBusy && Time.realtimeSinceStartup<deadline)yield return null;
                Assert.That(puzzle.IsBusy,Is.False);
                if(step==2)
                {
                    int storedBeforeResume=puzzle.Rack.Count;
                    ThreeDBoardNavigation.OpenSelector(); yield return null; yield return null;
                    Assert.That(WorkshopPlayerProfile.ContinueBoard,Is.EqualTo(ThreeDBoardProgress.Gumball));
                    WorkshopPlayerProfile.Continue(); yield return null; yield return null;
                    input=Object.FindFirstObjectByType<Radio3DInteraction>(); puzzle=input.GetComponent<Radio3DPuzzle>();
                    Assert.That(puzzle.Rack.Count,Is.EqualTo(storedBeforeResume));
                    Assert.That(puzzle.RemovedCount,Is.EqualTo(3));
                }
            }
            Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));
            Assert.That(WorkshopLives.Count,Is.EqualTo(WorkshopLives.MaxLives),"Completing a board does not consume a life.");
            Assert.That(puzzle.Trays[2].IsOpen || puzzle.Trays[3].IsOpen,Is.False);
            Assert.That(puzzle.Rack.Count,Is.Zero);
            Assert.That(puzzle.ReleasedPlateCount,Is.EqualTo(9));
            Assert.That(input.Radio.GetComponentsInChildren<Renderer>(),Is.Empty,"Every visible part comes away.");
            Assert.That(ThreeDBoardProgress.IsCompleted(ThreeDBoardProgress.Gumball),Is.True);
            Assert.That(WorkshopRunSave.HasRun(ThreeDBoardProgress.Gumball),Is.False);
            Assert.That(ThreeDBoardNavigation.NextScene(ThreeDBoardProgress.ToyPlane),Is.EqualTo(ThreeDBoardNavigation.Gumball));
            ThreeDBoardNavigation.Replay(ThreeDBoardProgress.Gumball); yield return null; yield return null;
            Assert.That(Object.FindFirstObjectByType<Radio3DPuzzle>().RemovedCount,Is.Zero);
            Assert.That(Object.FindFirstObjectByType<Gumball3DPrototypeBootstrap>(),Is.Not.Null);
            input=Object.FindFirstObjectByType<Radio3DInteraction>();
            puzzle=input.GetComponent<Radio3DPuzzle>();
            for(int step=0;step<input.TotalCount;step++)
            {
                var screw=input.FindHint(); Assert.That(screw,Is.Not.Null,"Replay move "+step);
                Vector2 point=input.View.WorldToScreenPoint(screw.transform.position);
                input.BeginPointer(point); input.EndPointer(point);
                Assert.That(screw.IsRemoved,Is.True,"Replay tap "+screw.name);
                float deadline=Time.realtimeSinceStartup+10;
                while(puzzle.IsBusy && Time.realtimeSinceStartup<deadline)yield return null;
                Assert.That(puzzle.IsBusy,Is.False);
            }
            Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));
            Assert.That(puzzle.Trays[2].IsOpen || puzzle.Trays[3].IsOpen,Is.False);
            yield return new ExitPlayMode();
        }
        [UnityTest] public IEnumerator DoorThenCrank_AcceptsTapsWithoutHintsOrRotation()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return DoorThenCrank_AcceptsTapsWithoutHintsOrRotationFlow();yield return new ExitPlayMode();
        }
        private static IEnumerator DoorThenCrank_AcceptsTapsWithoutHintsOrRotationFlow()
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);PlayerPrefs.DeleteKey(WorkshopLives.Key);WorkshopRunSave.Write("toy-shop-006","legacy-rebuild",new int[0],0,"legacy");
            Assert.That(ThreeDBoardNavigation.OpenLevel("toy-shop-006"),Is.True);yield return null;yield return null;Time.timeScale=12;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();
            var puzzle=input.GetComponent<Radio3DPuzzle>();
            for(int move=0;move<24;move++)
                {
                    var screw=input.Radio.GetComponentsInChildren<Radio3DScrew>().Where(s=>!s.IsRemoved && s.IsAccessible && (s.name.StartsWith("Coin Door ") || s.name.StartsWith("Crank "))).OrderByDescending(s=>puzzle.HasMatchingTray(s.ColorId)).First();
                    Physics.SyncTransforms();
                    Vector2 point=input.View.WorldToScreenPoint(screw.transform.position);
                    Assert.That(screw.IsAccessible,Is.True,screw.name+" blocked: "+screw.LockReason);
                    Assert.That(input.PickTapScrew(point),Is.SameAs(screw),screw.name+" blocked in normal view");
                    input.BeginPointer(point); input.EndPointer(point);
                    Assert.That(screw.IsRemoved,Is.True,screw.name+" did not accept tap");
                    float deadline=Time.realtimeSinceStartup+10;
                    while(puzzle.IsBusy && Time.realtimeSinceStartup<deadline)yield return null;
                    Assert.That(puzzle.IsBusy,Is.False);
                }
            Assert.That(puzzle.ReleasedPlateCount,Is.EqualTo(2));
        }
        [UnityTearDown] public IEnumerator Leave() { Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode(); }
    }
}

