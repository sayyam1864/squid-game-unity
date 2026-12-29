using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

/// <summary>
/// Builds the browser demo: the main menu and Level 1 only.
/// Menu: Tools > Build Web Demo (Level 1).
/// Command line: Unity -batchmode -quit -projectPath . -buildTarget WebGL -executeMethod WebDemoBuilder.Build
/// </summary>
public static class WebDemoBuilder
{
    private const string OutputFolder = "web";

    private static readonly string[] DemoScenes =
    {
        "Assets/Scenes/0.unity",
        "Assets/Scenes/1.unity",
    };

    [MenuItem("Tools/Build Web Demo (Level 1)")]
    public static void Build()
    {
        // web/vercel.json sends the matching Content-Encoding header.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
        PlayerSettings.WebGL.decompressionFallback = false;
        PlayerSettings.WebGL.template = "PROJECT:Demo";
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.WebGL.nameFilesAsHashes = true;
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Low);

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = DemoScenes,
            locationPathName = OutputFolder,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        });

        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("Web demo build failed: " + report.summary.result);
    }
}
