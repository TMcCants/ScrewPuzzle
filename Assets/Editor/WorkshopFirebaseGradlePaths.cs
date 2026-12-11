using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor.Android;
using UnityEngine;

// EDM's local Firebase Maven URI must escape spaces in Windows project paths.
public sealed class WorkshopFirebaseGradlePaths:IPostGenerateGradleAndroidProject
{
    public int callbackOrder=>10000;
    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string settings=Path.GetFullPath(Path.Combine(path,"..","settings.gradle"));
        if(!File.Exists(settings))settings=Path.Combine(path,"settings.gradle");
        if(!File.Exists(settings))throw new IOException("Generated Android settings.gradle was not found.");
        string source=File.ReadAllText(settings);
        if(!source.Contains("def unityProjectPath"))return;
        string root=Path.GetDirectoryName(Application.dataPath)+Path.DirectorySeparatorChar;
        string uri=new Uri(root).AbsoluteUri.TrimEnd('/');
        string updated=Regex.Replace(source,@"(?m)^(\s*)def unityProjectPath\s*=.*$",match=>match.Groups[1].Value+"def unityProjectPath = \""+uri+"\"");
        File.WriteAllText(settings,updated);
    }
}
