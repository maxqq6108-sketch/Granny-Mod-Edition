using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GrannyModEdition.Editor
{
    public static class GrannyAndroidBuild
    {
        public static void BuildAndroid()
        {
            string[] preferredScenes = { "Menu", "Scene", "EndScene" };
            string[] sceneGuids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/1_Scenes" });
            Dictionary<string, string> scenesByName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (string guid in sceneGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string name = Path.GetFileNameWithoutExtension(path);
                if (!scenesByName.ContainsKey(name))
                    scenesByName.Add(name, path);
            }

            List<string> scenes = new List<string>();
            foreach (string sceneName in preferredScenes)
            {
                if (scenesByName.TryGetValue(sceneName, out string scenePath))
                    scenes.Add(scenePath);
            }

            if (scenes.Count == 0)
                throw new InvalidOperationException("No scenes were found in Assets/1_Scenes. Android build was stopped.");

            EditorBuildSettings.scenes = scenes
                .Select(path => new EditorBuildSettingsScene(path, true))
                .ToArray();

            PlayerSettings.companyName = "Granny Mod Edition";
            PlayerSettings.productName = "Granny Mod Edition";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.grannymodedition.game");
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            EditorUserBuildSettings.buildAppBundle = false;

            string projectDirectory = Directory.GetParent(Application.dataPath).FullName;
            string outputDirectory = Path.Combine(projectDirectory, "Build");
            Directory.CreateDirectory(outputDirectory);
            string outputPath = Path.Combine(outputDirectory, "Granny-Mod-Edition.apk");

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes.ToArray(),
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            Debug.Log("Granny Mod Edition Android build scenes: " + string.Join(", ", scenes));
            BuildReport report = BuildPipeline.BuildPlayer(options);

            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Android build failed: " + report.summary.result + ". Errors: " + report.summary.totalErrors);

            Debug.Log("Android APK created: " + outputPath + " (" + report.summary.totalSize + " bytes)");
        }
    }
}