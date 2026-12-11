using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace ScrewPuzzle.Editor
{
    public sealed class WorkshopPlayBillingBuildCheck:IPreprocessBuildWithReport
    {
        [Serializable] private class Mode {public string androidStore;}
        public int callbackOrder=>0;
        public void OnPreprocessBuild(BuildReport report)
        {
            if(report.summary.platform!=BuildTarget.Android)return;
            var text=Resources.Load<TextAsset>("BillingMode");
            if(text==null || JsonUtility.FromJson<Mode>(text.text)?.androidStore!="GooglePlay")
                throw new BuildFailedException("Android billing must select GooglePlay in Assets/Resources/BillingMode.json. Do not ship a fake-store fallback.");
        }
    }
}
