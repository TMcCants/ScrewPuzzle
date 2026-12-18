using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ScrewPuzzle.Editor
{
    public sealed class WorkshopIosBuild : IPreprocessBuildWithReport
    {
        public const string BundleId = "com.lunyxinteractivestudios.screwpuzzle";
        public int callbackOrder => -100;

        public void OnPreprocessBuild(BuildReport report)
        {
            if(report.summary.platform == BuildTarget.iOS) Configure();
        }

        public static void Configure()
        {
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, BundleId);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
            PlayerSettings.iOS.appleDeveloperTeamID = "GUMSL3S2LP";
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
            PlayerSettings.bundleVersion = "1.0";
            PlayerSettings.iOS.buildNumber = "2";
            var icon = Resources.Load<Texture2D>("Art/Branding/UnscrewWonders_Legacy");
            if(icon == null) throw new BuildFailedException("The iOS app icon is missing.");
#pragma warning disable 618
            var sizes = PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.iOS);
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.iOS, sizes.Select(_ => icon).ToArray());
#pragma warning restore 618
        }

        // Also usable from Windows to verify Unity's generated Xcode project.
        public static void Export()
        {
            Configure();
            EditorUserBuildSettings.development = false;
            EditorUserBuildSettings.allowDebugging = false;
            var output = Environment.GetEnvironmentVariable("UNSCREW_IOS_EXPORT_PATH") ?? "Builds/iOS";
            var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            if(scenes.Length == 0 || scenes[0] != ThreeDBoardNavigation.Home)
                throw new BuildFailedException("The iOS build must start in the workshop home scene.");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = scenes, locationPathName = output, target = BuildTarget.iOS, options = BuildOptions.None
            });
            if(report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("iOS export failed: " + report.summary.result);
            Debug.Log("iOS local-save beta exported with " + scenes.Length + " scenes to " + output);
        }
    }
}
