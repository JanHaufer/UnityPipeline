using UnityEditor;
using UnityEngine;

public static class BuildScript
{
    [MenuItem("Build/Build Windows")]
    public static void BuildWindows()
    {
        string[] scenes = {
            "Assets/Scenes/SampleScene.unity",
        };

        string buildPath = "Builds/Windows/Application.exe";

        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = buildPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(buildPlayerOptions);

        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.LogError("Build failed: " + report.summary.result);
        }
        else
        {
            Debug.Log("Build succeeded: " + report.summary.totalSize + " bytes");
        }
    }
}
