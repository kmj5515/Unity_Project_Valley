using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace MyGift.EditorTools
{
    /// <summary>
    /// Windows build. Menu: MyGift/Build Windows.
    /// Command line: Unity.exe -batchmode -quit -projectPath . -executeMethod MyGift.EditorTools.BuildScript.BuildWindows
    /// </summary>
    public static class BuildScript
    {
        const string ScenePath = "Assets/Scenes/Game.unity";
        const string OutputDir = "Builds/Windows";

        [MenuItem("MyGift/Build Windows")]
        public static void BuildWindows()
        {
            PlayerSettings.productName = "MyGift";
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.resizableWindow = true;

            Directory.CreateDirectory(OutputDir);
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = Path.Combine(OutputDir, "MyGift.exe"),
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None,
            };

            var report = BuildPipeline.BuildPlayer(options);
            var s = report.summary;
            Debug.Log($"[MyGift] Build {s.result}: {s.outputPath} ({s.totalSize / (1024 * 1024)} MB, {s.totalErrors} errors, {s.totalTime})");

            if (Application.isBatchMode)
                EditorApplication.Exit(s.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
