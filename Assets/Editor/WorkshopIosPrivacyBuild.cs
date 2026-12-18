#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

namespace ScrewPuzzle.Editor
{
    public static class WorkshopIosPrivacyBuild
    {
        [PostProcessBuild(100)]
        public static void Configure(BuildTarget target,string output)
        {
            if(target!=BuildTarget.iOS)return;
            var path=Path.Combine(output,"Info.plist");
            var plist=new PlistDocument();plist.ReadFromFile(path);
            plist.root.SetString("NSUserTrackingUsageDescription","With your permission, advertising partners use your device identifier to personalize ads and measure their performance.");
            plist.WriteToFile(path);
            var projectPath=PBXProject.GetPBXProjectPath(output);
            var project=new PBXProject();project.ReadFromFile(projectPath);
            project.AddFrameworkToProject(project.GetUnityFrameworkTargetGuid(),"AppTrackingTransparency.framework",true);
            project.WriteToFile(projectPath);
        }
    }
}
#endif
