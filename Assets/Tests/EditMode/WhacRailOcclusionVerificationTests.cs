using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests
{
    public sealed class WhacRailOcclusionVerificationTests:WorkshopRunTestIsolation
    {
        [Serializable]private sealed class Head{public string name,beforeReason;public bool beforeAccessible,afterAccessible;}
        [Serializable]private sealed class Report{public Head[] heads;}
        [UnityTest]public IEnumerator PurpleRailBlocksInnerFrontDeckHeadsUntilShellRemoval()
        {
            PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();
            yield return Verify();yield return new ExitPlayMode();
        }
        private static IEnumerator Verify()
        {
            const string id="vintage-arcade-007";WorkshopRunSave.Clear(id);PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(id));
            Assert.That(ThreeDBoardNavigation.OpenLevel(id),Is.True);yield return null;yield return null;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();
            var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var deck=parts.Single(p=>p.name=="Play Deck Assembly");var shell=parts.Single(p=>p.name=="Cabinet Shell Assembly");
            var heads=Enumerable.Range(0,7).Select(n=>deck.Fasteners.Single(s=>s.name=="Play Deck "+n)).ToArray();
            Physics.SyncTransforms();var report=new Report{heads=heads.Select(h=>new Head{name=h.name,beforeAccessible=h.IsAccessible,beforeReason=h.LockReason}).ToArray()};
            var capture=typeof(WorkshopDecorativeOcclusionTests).GetMethod("CaptureMount",BindingFlags.Static|BindingFlags.NonPublic);
            capture.Invoke(null,new object[]{"Whac-Purple-Rail-Before",input.Radio,heads[3]});
            shell.gameObject.SetActive(false);Physics.SyncTransforms();
            for(int n=0;n<heads.Length;n++)report.heads[n].afterAccessible=heads[n].IsAccessible;
            capture.Invoke(null,new object[]{"Whac-Purple-Rail-After",input.Radio,heads[3]});
            System.IO.File.WriteAllText("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/WhacPurpleRailVerification.json",JsonUtility.ToJson(report,true));
            for(int n=1;n<=5;n++)
            {
                Assert.That(report.heads[n].beforeAccessible,Is.False,heads[n].name);
                Assert.That(report.heads[n].beforeReason,Does.Contain("cabinet shell"),heads[n].name);
                Assert.That(report.heads[n].afterAccessible,Is.True,heads[n].name);
            }
        }
        [UnityTearDown]public IEnumerator Leave(){if(Application.isPlaying)yield return new ExitPlayMode();}
    }
}
