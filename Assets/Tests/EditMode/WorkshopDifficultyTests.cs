using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ScrewPuzzle.Tests
{
    public class WorkshopDifficultyTests : WorkshopRunTestIsolation
    {
        private static int Match(ScrewColorId[] trays,bool[] active,ScrewColorId color)
        {
            for(int i=0;i<trays.Length;i++)if(active[i] && trays[i]==color)return i;
            return -1;
        }
        private static bool Exposed(string name,string[] prefixes)
        {
            foreach(string prefix in prefixes)if(name.StartsWith(prefix+" "))return true;
            return false;
        }
        private static bool CarExposed(string name) => !name.StartsWith("Inner ") && !name.StartsWith("Roof ") && name!="Nose 1" && name!="Nose 2" && name!="Rear 1" && name!="Rear 2";
        [TestCase(3)] [TestCase(4)]
        public void ThousandChallengeSeeds_PreserveTheirRackDemandAndAFreeTraySolution(int demand)
        {
            var variants=new HashSet<string>();
            for(int seed=1;seed<=1000;seed++)
            {
                var layout=new PlaneScrewLayout(seed,demand);
                var again=new PlaneScrewLayout(seed,demand);
                CollectionAssert.AreEqual(layout.Colors,again.Colors);
                CollectionAssert.AreEqual(layout.Sockets,again.Sockets);
                variants.Add(string.Join(",",layout.Colors)+"/"+string.Join(",",layout.Sockets));
                int next=2,mask=0,peak=0;
                var trays=new[]{layout.Trays[0],layout.Trays[1]};
                var counts=new int[2];
                var active=new[]{true,true};
                var rack=new List<ScrewColorId>();
                System.Action<int> fill=tray=>
                {
                    if(++counts[tray]!=3)return;
                    counts[tray]=0;
                    active[tray]=next<layout.Trays.Length;
                    if(active[tray])trays[tray]=layout.Trays[next++];
                };
                foreach(int index in layout.Solution)
                {
                    int cover=layout.PhysicalCovers[index/3];
                    Assert.That((mask&(1<<index))==0 && (cover<0 || ((mask>>(cover*3))&7)==7),Is.True);
                    int tray=Match(trays,active,layout.Colors[index]);
                    if(tray<0)rack.Add(layout.Colors[index]); else fill(tray);
                    bool moved;
                    do
                    {
                        moved=false;
                        for(int i=0;i<rack.Count;i++)
                        {
                            int match=Match(trays,active,rack[i]);
                            if(match<0)continue;
                            rack.RemoveAt(i); fill(match); moved=true; break;
                        }
                    }while(moved);
                    peak=Mathf.Max(peak,rack.Count);
                    Assert.That(rack.Count,Is.LessThan(Radio3DPuzzle.RackCapacity),"Seed "+seed);
                    mask|=1<<index;
                }
                Assert.That(peak,Is.EqualTo(demand));
                Assert.That(mask,Is.EqualTo((1<<27)-1));
                Assert.That(rack,Is.Empty);
                CollectionAssert.AreEqual(new[]{0,0},counts);
            }
            Assert.That(variants.Count,Is.GreaterThan(900));
        }

        [UnityTest] public IEnumerator LaterBoards_HaveVisibleGates_RackPlanning_AndFinishWithTwoFreeTrays()
        {
            WorkshopRunSave.Write("toy-shop-002","legacy-rebuild",new int[0],0,"legacy");EditorSceneManager.OpenScene(ThreeDBoardNavigation.ToyCar);
            yield return new EnterPlayMode(); yield return null; yield return null;Time.timeScale=8;
            string[] scenes={ThreeDBoardNavigation.ToyCar,ThreeDBoardNavigation.ToyRobot,ThreeDBoardNavigation.ToyTrain,ThreeDBoardNavigation.ToyPlane};
            string[][] exposed={new[]{"Near","Underbody","Far Rear Wheel","Far Front Wheel"},new[]{"Chest","Right","Head","Soles"},new[]{"Engine","Nose"},new[]{"Near Wing","Tail"}};
            int[] demands={3,3,4,4};
            for(int level=0;level<scenes.Length;level++)
            {
                if(level>0){if(level==1)WorkshopRunSave.Write("toy-shop-003","legacy-rebuild",new int[0],0,"legacy");if(level==3)WorkshopRunSave.Write("toy-shop-005","legacy-rebuild",new int[0],1144,"legacy");if(level==2)WorkshopRunSave.Write("toy-shop-004","legacy-rebuild",new int[0],1144,"legacy");SceneManager.LoadScene(scenes[level]);yield return null;yield return null;}
                var input=Object.FindFirstObjectByType<Radio3DInteraction>();
                var puzzle=input.GetComponent<Radio3DPuzzle>();
                var screws=input.Radio.GetComponentsInChildren<Radio3DScrew>();
                foreach(var screw in screws)
                    if(level==0)Assert.That(screw.IsAccessible,Is.EqualTo(level==0?CarExposed(screw.name):Exposed(screw.name,exposed[level])),
                        scenes[level]+" initial "+screw.name+": "+screw.LockReason);
                var initialAccess=screws.ToDictionary(s=>s.name,s=>s.IsAccessible);
                string[] route;
                if(level==0)route=ToyCar3DPrototypeBootstrap.Solution;
                else if(level==1)route=ToyRobot3DPrototypeBootstrap.Solution;
                else if(level==2)route=ToyTrain3DPrototypeBootstrap.Solution;
                else if(level==3)route=ToyPlane3DPrototypeBootstrap.Solution;
                else
                {
                    var layout=level==2?Object.FindFirstObjectByType<ToyTrain3DPrototypeBootstrap>().Layout:
                        Object.FindFirstObjectByType<ToyPlane3DPrototypeBootstrap>().Layout;
                    route=layout.Solution.Select(index=>screws[index].name).ToArray();
                }
                int peak=0,checkpoint=level==0?42:level==2?19:level==1?4:25;
                for(int move=0;move<route.Length;move++)
                {
                    var screw=GameObject.Find(route[move]).GetComponent<Radio3DScrew>();
                    Assert.That(screw.IsAccessible,Is.True,scenes[level]+" "+screw.name+": "+screw.LockReason);
                    input.Radio.rotation=Quaternion.FromToRotation(screw.transform.localRotation*Vector3.up,Vector3.back);
                    Physics.SyncTransforms();
                    if(level==3)Assert.That(input.FrameScrewForHint(screw),Is.True,screw.name);
                    Vector2 point=input.View.WorldToScreenPoint(screw.transform.position);
                    Assert.That(input.PickScrew(point),Is.EqualTo(screw),screw.name+" must be visible and tappable after its guard comes away");
                    input.BeginPointer(point);input.EndPointer(point);
                    Assert.That(screw.IsRemoved,Is.True,screw.name);
                    float deadline=Time.realtimeSinceStartup+8;
                    while(puzzle.IsBusy && Time.realtimeSinceStartup<deadline)yield return null;
                    Assert.That(puzzle.IsBusy,Is.False);
                    Assert.That(puzzle.State,Is.Not.EqualTo(Radio3DPuzzle.PuzzleState.Lost),screw.name);
                    peak=Mathf.Max(peak,puzzle.Rack.Count);
                    if(move==checkpoint)
                    {
                        Assert.That(puzzle.Rack.Count,Is.EqualTo(demands[level]));
                        SceneManager.LoadScene(scenes[level]);yield return null;yield return null;
                        input=Object.FindFirstObjectByType<Radio3DInteraction>();puzzle=input.GetComponent<Radio3DPuzzle>();
                        Assert.That(puzzle.RemovedCount,Is.EqualTo(move+1));
                        Assert.That(puzzle.Rack.Count,Is.EqualTo(demands[level]));
                    }
                }
                Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));
                Assert.That(peak,Is.EqualTo(demands[level]));
                Assert.That(puzzle.Trays[2].IsOpen || puzzle.Trays[3].IsOpen,Is.False);
                Assert.That(WorkshopLives.Count,Is.EqualTo(5));
                input.ResetExperiment();
                foreach(var screw in input.Radio.GetComponentsInChildren<Radio3DScrew>())
                    Assert.That(screw.IsAccessible,Is.EqualTo(initialAccess[screw.name]),"Restart "+screw.name);
            }
            yield return new ExitPlayMode();
        }
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();}
    }
}




