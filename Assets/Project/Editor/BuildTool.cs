using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildTool
{
    const string BuildFolder = "Builds";
    const string Version = "0.1";

    [MenuItem("MobileDefense/Build/Android")]
    public static void BuildAndroid()
    {
        Build(false);
    }

    [MenuItem("MobileDefense/Build/Android Development")]
    public static void BuildAndroidDevelopment()
    {
        Build(true);
    }

    static void Build(bool development)
    {
        PlayerSettings.bundleVersion = Version;

        string buildName = string.Format("{0}_{1}{2}", PlayerSettings.productName, Version, development ? "_Dev" : "");
        string outputPath = Path.Combine(BuildFolder, "Android", string.Format("{0}.apk", buildName));

        BuildPlayerOptions options = new BuildPlayerOptions();
        options.scenes = GetScenes();
        options.locationPathName = outputPath;
        options.target = BuildTarget.Android;
        options.targetGroup = BuildTargetGroup.Android;
        options.options = development ? BuildOptions.Development | BuildOptions.ConnectWithProfiler : BuildOptions.None;

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result != BuildResult.Succeeded)
        {
            Debug.LogError(string.Format("BUILD {0}: {1} ({2} errors)", summary.result, buildName, summary.totalErrors));

            return;
        }

        Debug.Log(string.Format("BUILD Succeeded: {0} ({1:F1} MB)", outputPath, new FileInfo(outputPath).Length / (1024f * 1024f)));
    }

    static string[] GetScenes()
    {
        List<string> scenes = new List<string>();

        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled)
            {
                scenes.Add(scene.path);
            }
        }

        return scenes.ToArray();
    }
}
