using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ScrewPuzzle.Tests
{
    public sealed class TrainPresentationTests : WorkshopRunTestIsolation
    {
        [UnityTest]
        public IEnumerator NaturalShellBlocking_LidsRequirePurchaseConfirmation_AndStatesRestore()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Selector);
            yield return new EnterPlayMode();Time.timeScale=8;
            WorkshopEconomy.Ensure();PlayerPrefs.SetString(WorkshopEconomy.Key,System.Text.RegularExpressions.Regex.Replace(PlayerPrefs.GetString(WorkshopEconomy.Key),"\"coins\":\\s*\\d+","\"coins\":2000")); yield return null;
            ThreeDBoardNavigation.OpenToyTrain(); yield return null; yield return null;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();
            Assert.That(input,Is.Not.Null,"Train interaction must be initialized");
            var puzzle=input.GetComponent<Radio3DPuzzle>();
            var screwOrder=input.Radio.GetComponentsInChildren<Radio3DScrew>().Select(s=>s.name).ToArray();
            Assert.That(input.Radio != null,Is.True,"Train model must be initialized");
            var cab=input.Radio.GetComponentsInChildren<Radio3DScrew>(true).Single(s=>s.name=="Boiler 0");
            var headTransform=cab.transform.Find("Head Visual");
            Assert.That(headTransform,Is.Not.Null,"Cab head should exist");
            var head=headTransform.GetComponent<Renderer>();
            var properties=new MaterialPropertyBlock(); head.GetPropertyBlock(properties);
            Assert.That(properties.GetColor("_Color"),Is.Not.EqualTo(head.sharedMaterial.color));
            input.Radio.rotation=Quaternion.FromToRotation(Vector3.back,Vector3.back);
            yield return null; Physics.SyncTransforms();
            Vector2 point=input.View.WorldToScreenPoint(cab.transform.position);
            Assert.That(input.PickVisibleScrew(point),Is.Not.EqualTo(cab),"The engine shell visibly covers the service head.");
            Assert.That(cab.IsAccessible,Is.False,"The engine shell physically covers the boiler service head.");
            Assert.That(input.PickScrew(point),Is.Not.EqualTo(cab));
            Assert.That(GameObject.Find("Lock Marker Cab 0"),Is.Null);
            Assert.That(puzzle.RemovedCount,Is.Zero);
            Assert.That(WorkshopRunSave.HasRun(ThreeDBoardProgress.ToyTrain),Is.True);
            var unmatched=FindUnmatched(input,puzzle);
            input.Radio.rotation=Quaternion.FromToRotation(unmatched.transform.localRotation*Vector3.up,Vector3.back);
            yield return null; Physics.SyncTransforms();
            point=input.View.WorldToScreenPoint(unmatched.transform.position);
            input.BeginPointer(point);input.EndPointer(point);
            Assert.That(puzzle.RemovedCount,Is.EqualTo(1));
            yield return ToyTrain3DTests.Wait(puzzle);
            Assert.That(puzzle.Rack.Count,Is.EqualTo(1));
            var availableHead=unmatched.transform.Find("Head Visual").GetComponent<Renderer>(); availableHead.GetPropertyBlock(properties);
            Assert.That(properties.GetColor("_Color"),Is.EqualTo(availableHead.sharedMaterial.color));
            var lid=GameObject.Find("Tray Lid 2");
            lid.GetComponent<Button>().onClick.Invoke();
            Assert.That(puzzle.Trays[2].IsOpen,Is.False);
            Assert.That(GameObject.Find("Booster Dialog"),Is.Not.Null);
            GameObject.Find("Cancel Booster").GetComponent<Button>().onClick.Invoke();
            Assert.That(puzzle.Trays[2].IsOpen,Is.False);
            GameObject.Find("Unlock Tray 2").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Use Booster").GetComponent<Button>().onClick.Invoke();
            Assert.That(puzzle.Trays[2].IsOpen,Is.True);
            Assert.That(puzzle.Trays[3].IsOpen,Is.False);
            float lidDeadline=Time.realtimeSinceStartup+3f;
            while(lid.activeSelf && Time.realtimeSinceStartup<lidDeadline)yield return null;
            Assert.That(lid.activeSelf,Is.False);
            ThreeDBoardNavigation.OpenToyTrain();yield return null;yield return null;
            input=Object.FindFirstObjectByType<Radio3DInteraction>();puzzle=input.GetComponent<Radio3DPuzzle>();
            Assert.That(puzzle.Trays[2].IsOpen,Is.True);
            Assert.That(GameObject.Find("Tray Lid 2"),Is.Null,"Resume must keep an unlocked lid open");
            input.ResetExperiment();yield return null;
            Assert.That(puzzle.Trays[2].IsOpen,Is.False);
            Assert.That(GameObject.Find("Tray Lid 2"),Is.Not.Null);
            var layout=Object.FindFirstObjectByType<ToyTrain3DPrototypeBootstrap>().Layout;
            var restored=new System.Collections.Generic.Dictionary<string,Radio3DScrew>();
            foreach(var screw in input.Radio.GetComponentsInChildren<Radio3DScrew>()) restored.Add(screw.name,screw);
            var screws=new Radio3DScrew[screwOrder.Length];
            for(int i=0;i<screws.Length;i++) screws[i]=restored[screwOrder[i]];
            while(!GameObject.Find("Boiler 0").GetComponent<Radio3DScrew>().IsAccessible)
            {
                Assert.That(puzzle.TryAdd(input.FindHint()),Is.True);
                yield return ToyTrain3DTests.Wait(puzzle);
            }
            yield return null;
            cab=restored["Boiler 0"];head=cab.transform.Find("Head Visual").GetComponent<Renderer>();head.GetPropertyBlock(properties);
            Assert.That(cab.IsAccessible,Is.True);
            Assert.That(properties.GetColor("_Color"),Is.EqualTo(head.sharedMaterial.color));
            Assert.That(GameObject.Find("Lock Marker "+cab.name),Is.Null);
            while(puzzle.RemovedCount<input.TotalCount)
            {
                Assert.That(puzzle.TryAdd(input.FindHint()),Is.True);
                yield return ToyTrain3DTests.Wait(puzzle);
            }
            yield return null;
            Assert.That(puzzle.HasQueuedTrays,Is.False);
            var unneeded=GameObject.Find("Unlock Tray 2").GetComponent<Button>();
            Assert.That(unneeded.interactable,Is.False);
            Assert.That(unneeded.GetComponentInChildren<Text>().text,Is.EqualTo("✓"));
            unneeded.onClick.Invoke();
            Assert.That(GameObject.Find("Booster Dialog"),Is.Null);
            input.ResetExperiment();yield return null;
            Assert.That(cab.IsAccessible,Is.False,"Restart restores the engine shell.");
            head.GetPropertyBlock(properties);
            Assert.That(properties.GetColor("_Color"),Is.Not.EqualTo(head.sharedMaterial.color));
        }
        private static Radio3DScrew FindUnmatched(Radio3DInteraction input,Radio3DPuzzle puzzle)
        {
            foreach(var screw in input.Radio.GetComponentsInChildren<Radio3DScrew>())
            {
                bool matched=false;
                foreach(var tray in puzzle.Trays) if(tray.IsOpen && tray.HasColor && tray.Color==screw.ColorId)matched=true;
                if(screw.IsAccessible && !matched)return screw;
            }
            Assert.Fail("Expected an accessible screw whose color has no open tray");
            return null;
        }
        [UnityTearDown] public IEnumerator LeavePlayMode(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();}
    }
}


