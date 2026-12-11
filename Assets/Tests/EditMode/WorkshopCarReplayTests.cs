using System; using System.Collections; using System.Collections.Generic; using System.Linq; using NUnit.Framework; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.TestTools; using Object=UnityEngine.Object; namespace ScrewPuzzle.Tests { public class WorkshopCarReplayTests:WorkshopRunTestIsolation { const string Output="C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/"; [UnityTest] public IEnumerator ExportGeometry(){EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Inspect();yield return new ExitPlayMode();}        [Serializable]public class Geometry{public string[] names;public Node[] nodes;}
        [Serializable]public class Node{public string name;public int group;public int[] covers,screwCovers;public string baseline;}
        private static IEnumerator Inspect()
        {
            PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey("toy-shop-002")); WorkshopRunSave.Clear("toy-shop-002"); WorkshopRunSave.Write("toy-shop-002","legacy-rebuild",new int[0],0,"legacy"); ThreeDBoardNavigation.OpenLevel("toy-shop-002"); yield return null; yield return null;var input=Object.FindFirstObjectByType<Radio3DInteraction>();var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var all=parts.SelectMany(p=>p.Fasteners).ToArray();var nodes=new List<Node>();
            var rotation=input.Radio.rotation;input.Radio.rotation=Quaternion.Euler(0,155,0);input.Radio.rotation=Quaternion.Euler(85,0,0);input.Radio.rotation=rotation;
            
            foreach(var part in parts)part.gameObject.SetActive(false);foreach(var s in all)s.gameObject.SetActive(false);
            for(int f=0;f<parts.Length;f++)foreach(var s in parts[f].Fasteners)
            {
                s.gameObject.SetActive(true);var node=new Node{name=s.name,group=f,baseline=s.LockReason};var covers=new List<int>();var screwCovers=new List<int>();
                for(int p=0;p<parts.Length;p++){parts[p].gameObject.SetActive(true);if(!s.IsAccessible)covers.Add(p);parts[p].gameObject.SetActive(false);}
                for(int h=0;h<all.Length;h++){if(all[h]==s)continue;all[h].gameObject.SetActive(true);if(!s.IsAccessible)screwCovers.Add(h);all[h].gameObject.SetActive(false);}
                node.covers=covers.ToArray();node.screwCovers=screwCovers.ToArray();nodes.Add(node);s.gameObject.SetActive(false);
            }
            foreach(var p in parts)p.gameObject.SetActive(true);foreach(var s in all)s.gameObject.SetActive(true);
            System.IO.File.WriteAllText(Output+"CarReplayGeometry.json",JsonUtility.ToJson(new Geometry{names=parts.Select(p=>p.name).ToArray(),nodes=nodes.ToArray()},true));
            Assert.That(nodes.Where(n=>!string.IsNullOrEmpty(n.baseline)).Select(n=>n.name+": "+n.baseline),Is.Empty);Assert.That(nodes.Where(n=>n.covers.Contains(n.group)).Select(n=>n.name),Is.Empty);
        }

        private const string Id=WorkshopCarReplay.LevelId;
        [Test] public void RewardsAreAtomicPerVariationAndAttempt()
        {
            PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":0,\"bonusPolicy\":1}");
            Assert.That(WorkshopEconomy.RewardWin(Id,"campaign"),Is.EqualTo(15));
            foreach(int seed in Enumerable.Range(101,3))
            {
                Assert.That(WorkshopEconomy.RewardWin(Id,"new-"+seed,seed),Is.EqualTo(8));
                Assert.That(WorkshopEconomy.RewardWin(Id,"new-"+seed,102),Is.Zero,"Attempt cannot be paid twice, even with a different variant");
                Assert.That(WorkshopEconomy.HasCompletedCarReplay(seed),Is.True);
                Assert.That(WorkshopEconomy.RewardWin(Id,"again-"+seed,seed),Is.EqualTo(3));
            }
            Assert.That(WorkshopCarReplay.CompletedCount,Is.EqualTo(3));
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(48));
            Assert.That(WorkshopEconomy.RewardWin("toy-shop-003","other",101),Is.EqualTo(15));
        }
        [Test] public void SelectionPersistsUntilWonThenVisitsAllThreeWithoutRepeating()
        {
            PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":0,\"bonusPolicy\":1}");PlayerPrefs.DeleteKey(WorkshopCarReplay.SelectionKey);WorkshopRunSave.Clear(Id);
            PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id));Assert.That(WorkshopCarReplay.Select(),Is.EqualTo(400));
            PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id),1);
            foreach(int seed in Enumerable.Range(401,3))
            {
                Assert.That(WorkshopCarReplay.Select(),Is.EqualTo(seed));WorkshopCarReplay.Remember(seed,"attempt-"+seed);
                Assert.That(WorkshopCarReplay.Select(),Is.EqualTo(seed),"Unfinished and failed attempts retain the recipe");
                WorkshopEconomy.RewardWin(Id,"attempt-"+seed,seed);
            }
            Assert.That(WorkshopCarReplay.Select(),Is.EqualTo(401));
            WorkshopRunSave.Write(Id,"legacy",new[]{0},4,"old");
            Assert.That(WorkshopCarReplay.Select(),Is.EqualTo(4),"Legacy saved seeds keep their original meaning");
            WorkshopRunSave.Clear(Id);
        }
        [Test] public void RecipesChangeIndividualColorsAndOrdersRatherThanRelabeling()
        {
            var recipes=Enumerable.Range(101,3).Select(s=>new WorkshopCarReplayRecipe(s)).ToArray();
            foreach(var r in recipes)
            {
                Assert.That(r.Colors.Sum(a=>a.Length),Is.EqualTo(84));Assert.That(r.Solution.Distinct().Count(),Is.EqualTo(84));
                foreach(int color in Enumerable.Range(0,5))Assert.That(r.Colors.SelectMany(a=>a).Count(c=>c==color),Is.EqualTo(r.Orders.Count(c=>c==color)*3));
                foreach(var a in r.Colors)Assert.That(a.Distinct().Count(),Is.GreaterThanOrEqualTo(2));
            }
            for(int i=0;i<3;i++)for(int j=i+1;j<3;j++)
            {
                var a=recipes[i].Colors.SelectMany(c=>c).ToArray();var b=recipes[j].Colors.SelectMany(c=>c).ToArray();
                Assert.That(Enumerable.Range(0,5).Any(c=>a.Select((v,k)=>new{v,k}).Where(x=>x.v==c).Select(x=>b[x.k]).Distinct().Count()>1),Is.True);
                Assert.That(recipes[i].Orders,Is.Not.EqualTo(recipes[j].Orders));
                Assert.That(recipes[i].Solution,Is.Not.EqualTo(recipes[j].Solution));
            }
        }
        [UnityTest,Timeout(420000)]public IEnumerator ThreePhoneVariationsSolveResumeAndPay(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(false);yield return new ExitPlayMode();}
        [UnityTest,Timeout(420000)]public IEnumerator ThreeTabletVariationsWithHints(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(true);yield return new ExitPlayMode();}
        private static IEnumerator Solve(bool hints)
        {
            PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":0,\"bonusPolicy\":1}");PlayerPrefs.DeleteKey(WorkshopLives.Key);
            PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id),1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,20);
            foreach(int seed in Enumerable.Range(101,3))
            {
                WorkshopRunSave.Clear(Id);WorkshopCarReplay.Remember(seed,"unpaid");WorkshopRunSave.Write(Id,"legacy-rebuild",new int[0],seed,"legacy");
                ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;Time.timeScale=12;
                var input=Object.FindFirstObjectByType<Radio3DInteraction>();var p=input.GetComponent<Radio3DPuzzle>();var r=new WorkshopCarReplayRecipe(seed);
                Assert.That(p.LayoutSeed,Is.EqualTo(seed));Assert.That(p.RemovedCount,Is.Zero);
                var palette=input.Radio.GetComponentsInChildren<Radio3DScrew>().ToDictionary(s=>s.name,s=>s.ColorId);
                string attempt=p.AttemptId;
                Assert.That(WorkshopRunSave.Read(Id).attemptId,Is.EqualTo(attempt),"Zero-move attempt saved");
                ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;
                input=Object.FindFirstObjectByType<Radio3DInteraction>();p=input.GetComponent<Radio3DPuzzle>();
                Assert.That(p.LayoutSeed,Is.EqualTo(seed));Assert.That(p.AttemptId,Is.EqualTo(attempt));
                input.ResetExperiment();Assert.That(p.LayoutSeed,Is.EqualTo(seed));Assert.That(p.AttemptId,Is.Not.EqualTo(attempt));attempt=p.AttemptId;
                Capture("CarReplay"+seed+(hints?"Tablet":"Phone"));
                int peak=0;bool resumedRack=false,resumedDeep=false;
                for(int n=0;n<84;n++)
                {
                    var s=hints?input.FindHint():GameObject.Find(r.Solution[n]).GetComponent<Radio3DScrew>();
                    Assert.That(s,Is.Not.Null,"Hint "+n);Assert.That(s.name,Is.EqualTo(r.Solution[n]));
                    Assert.That(s.IsAccessible,Is.True,s.name+": "+s.LockReason);
                    Assert.That(input.FrameScrewForHint(s),Is.True,s.name+" needs tappable view");
                    var point=input.View.WorldToScreenPoint(s.transform.position);
                    Assert.That(input.PickTapScrew(point),Is.EqualTo(s),s.name);
                    input.BeginPointer(point);input.EndPointer(point);Assert.That(s.IsRemoved,Is.True,s.name);
                    yield return WorkshopArcadeCabinetTests.Settle(p);
                    peak=Mathf.Max(peak,p.Rack.Count);Assert.That(p.Rack.Count,Is.LessThan(5));
                    if(!resumedRack && p.Rack.Count==4 || !resumedDeep && n==42)
                    {
                        if(p.Rack.Count==4)resumedRack=true;if(n==42)resumedDeep=true;
                        int count=p.Rack.Count;
                        ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;
                        input=Object.FindFirstObjectByType<Radio3DInteraction>();p=input.GetComponent<Radio3DPuzzle>();
                        Assert.That(p.LayoutSeed,Is.EqualTo(seed));Assert.That(p.AttemptId,Is.EqualTo(attempt));
                        Assert.That(p.RemovedCount,Is.EqualTo(n+1));Assert.That(p.Rack.Count,Is.EqualTo(count));
                        foreach(var head in input.Radio.GetComponentsInChildren<Radio3DScrew>())Assert.That(head.ColorId,Is.EqualTo(palette[head.name]));
                    }
                }
                Assert.That(resumedRack && resumedDeep,Is.True);Assert.That(peak,Is.EqualTo(4));
                Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(p.ReleasedPlateCount,Is.EqualTo(13));
                Assert.That(p.Trays[2].IsOpen||p.Trays[3].IsOpen,Is.False);Assert.That(WorkshopLives.Count,Is.EqualTo(5));
                Assert.That(p.CoinReward,Is.EqualTo(8));Assert.That(WorkshopCarReplay.CompletedCount,Is.EqualTo(seed-100));
                Assert.That(WorkshopRunSave.Read(Id),Is.Null);
                Capture("CarReplay"+seed+"Win"+(hints?"Tablet":"Phone"));
                // Same recipe on explicit same-board restart pays only the repeat reward.
                input.ResetExperiment();Assert.That(p.LayoutSeed,Is.EqualTo(seed));
                foreach(string name in r.Solution){Assert.That(p.TryAdd(GameObject.Find(name).GetComponent<Radio3DScrew>()),Is.True,name);yield return WorkshopArcadeCabinetTests.Settle(p);}
                Assert.That(p.CoinReward,Is.EqualTo(3));
            }
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(33));Assert.That(WorkshopCarReplay.Status,Is.EqualTo("1 DONE  •  2 DONE  •  3 DONE"));
        }
        internal static void Capture(string name)
        {
            var canvas=Object.FindFirstObjectByType<Canvas>();var view=Object.FindFirstObjectByType<Radio3DInteraction>().View;var mode=canvas.renderMode;var camera=canvas.worldCamera;float distance=canvas.planeDistance;var previous=RenderTexture.active;var target=new RenderTexture(Screen.width,Screen.height,24);var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            try{canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=view;canvas.planeDistance=.5f;view.targetTexture=target;Canvas.ForceUpdateCanvases();view.Render();RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();System.IO.File.WriteAllBytes(Output+name+".png",texture.EncodeToPNG());}
            finally{view.targetTexture=null;RenderTexture.active=previous;canvas.renderMode=mode;canvas.worldCamera=camera;canvas.planeDistance=distance;Object.Destroy(texture);target.Release();Object.Destroy(target);}
        }
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}

}}





