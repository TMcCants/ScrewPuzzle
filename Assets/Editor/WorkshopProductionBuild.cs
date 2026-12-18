using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ScrewPuzzle.Editor
{
    public static class WorkshopProductionBuild
    {
        public static void Android()
        {
            var password=Environment.GetEnvironmentVariable("UNSCREW_UPLOAD_PASSWORD");
            if(string.IsNullOrEmpty(password))throw new BuildFailedException("Upload signing password is required.");
            var ads=WorkshopAdSettings.Read();
            if(!ads.liveAdsEnabled || ads.testAdsEnabled || !ads.ValidLiveUnits)
                throw new BuildFailedException("Production requires valid live ad units and privacy gating.");
            PlayerSettings.bundleVersion="1.0";
            PlayerSettings.Android.bundleVersionCode=15;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,WorkshopIosBuild.BundleId);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
            PlayerSettings.Android.targetSdkVersion=(AndroidSdkVersions)36;
            EditorUserBuildSettings.buildAppBundle=true;
            EditorUserBuildSettings.development=false;
            EditorUserBuildSettings.allowDebugging=false;
            PlayerSettings.Android.useCustomKeystore=true;
            PlayerSettings.Android.keystoreName=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".unscrew-wonders-signing","upload.jks");
            PlayerSettings.Android.keyaliasName="upload";
            PlayerSettings.Android.keystorePass=password;PlayerSettings.Android.keyaliasPass=password;
            try
            {
                var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
                var path=Environment.GetEnvironmentVariable("UNSCREW_ANDROID_OUTPUT")??"Builds/UnscrewWonders-1.0-15.aab";
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {scenes=scenes,locationPathName=path,target=BuildTarget.Android,options=BuildOptions.None});
                if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("Production Android build failed.");
                Debug.Log("Production Android bundle succeeded: "+path+"; scenes="+scenes.Length+"; errors="+report.summary.totalErrors);
            }
            finally
            {
                PlayerSettings.Android.keystorePass="";PlayerSettings.Android.keyaliasPass="";
                PlayerSettings.Android.keystoreName="";PlayerSettings.Android.keyaliasName="";PlayerSettings.Android.useCustomKeystore=false;
                AssetDatabase.SaveAssets();
            }
        }
    }
}
