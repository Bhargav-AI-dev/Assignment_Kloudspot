using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class FactoryBuild
{
    [MenuItem("Factory/Build Windows player")]
    public static void Windows()
    {
        var options=new BuildPlayerOptions {
            scenes=new[]{"Assets/Scenes/Factory.unity"},
            target=BuildTarget.StandaloneWindows64,
            locationPathName="Builds/Windows/FactoryTwin.exe"
        };
        BuildReport report=BuildPipeline.BuildPlayer(options);
        if(report.summary.result!=BuildResult.Succeeded)
            throw new System.Exception("Factory player build failed: "+report.summary.result);
        Debug.Log("Built "+report.summary.outputPath);
    }
}
