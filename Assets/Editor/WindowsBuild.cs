using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System;
using System.IO;
using System.Linq;
public static class WindowsBuild
{
    public static void Build(){
        var catalog=JsonUtility.FromJson<GameFlow.Catalog>(File.ReadAllText("Assets/Resources/Levels.json"));
        var scenes=catalog.levels.Select(level=>"Assets/Scenes/"+level.scene+".unity").ToArray();
        foreach(var path in scenes)if(!File.Exists(path))throw new Exception("Missing level scene: "+path);
        EditorBuildSettings.scenes=scenes.Select(path=>new EditorBuildSettingsScene(path,true)).ToArray();
        PlayerSettings.productName="Scale";PlayerSettings.companyName="Scale";
        PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        string output="Builds/Windows/Scale.exe";var args=Environment.GetCommandLineArgs();for(int i=0;i<args.Length-1;i++)if(args[i]=="-scaleBuildPath")output=args[i+1];
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=scenes,locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed: "+report.summary.result);
    }
}

