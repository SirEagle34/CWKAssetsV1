#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class SceneBundleMaker
{
    private const string BundleName = "MainScenesBundle";
    private const string OutputRoot = "AssetBundles";

    // These names are intentionally explicit: unrelated test or editor scenes
    // must not accidentally be included in the production scene bundle.
    // Startup and bootstrap/navigation scenes must stay in the player (Build Settings).
    private static readonly string[] PlayerOnlySceneNames =
    {
        "Init",
        "StartupScene",
        "BootVideoScene",
        "AssetBundleDownloadScene",
        "ChooseGame",
        "AppReloadScene"
    };

    private static readonly string[] SceneNames =
    {
        "VersionCheckScene",
        "FrontEndScene",
        "BattleScene",
        "ClanBattleScene",
        "ConnectScene",
        "login",

        "CWK_002_LoadingScreen",
        "CWK_002_VersionCheckScene",
        "CWK_002_ConnectScreen",
        "CWK_002_Login",
        "CWK_002_FrontEndScene",
        "CWK_002_BattleScene",
        "CWK_002_ClanBattleScene",

        // CWK_0001 low-resolution scene variants, when present.
        "low_LoadingScreen",
        "low_VersionCheckScene",
        "low_AssetBundleDownloadScene",
        "low_ConnectScene",
        "low_FrontEndScene",
        "low_BattleScene"
    };

    [MenuItem("Tools/CWK/Build/Build Scene Bundle (Android)")]
    public static void BuildAndroidSceneBundle()
    {
        BuildSceneBundle(BuildTarget.Android, BuildTargetGroup.Android, "Android");
    }

    [MenuItem("Tools/CWK/Build/Build Scene Bundle (Windows 64-bit)")]
    public static void BuildWindowsSceneBundle()
    {
        BuildSceneBundle(BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone, "Windows");
    }

    [MenuItem("Tools/CWK/Build/Build Scene Bundle (iOS)")]
    public static void BuildIOSSceneBundle()
    {
        BuildSceneBundle(BuildTarget.iOS, BuildTargetGroup.iOS, "iOS");
    }

    private static void BuildSceneBundle(
        BuildTarget target,
        BuildTargetGroup targetGroup,
        string platformFolder)
    {
        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(targetGroup, target))
        {
            throw new BuildFailedException(
                "Could not switch the active build target to " + target + ".");
        }

        string outputDirectory = Path.Combine(OutputRoot, platformFolder);

        string[] guids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets" });
        Dictionary<string, string> scenesByName =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string sceneName = Path.GetFileNameWithoutExtension(path);
            if (!scenesByName.ContainsKey(sceneName))
                scenesByName.Add(sceneName, path);
        }

        // Remove stale MainScenesBundle assignments first. This is important when a scene
        // is moved back to Build Settings and removed from the bundle allow-list.
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            AssetImporter existingImporter = AssetImporter.GetAtPath(path);
            if (existingImporter != null &&
                string.Equals(existingImporter.assetBundleName, BundleName, StringComparison.OrdinalIgnoreCase))
            {
                existingImporter.assetBundleName = string.Empty;
                existingImporter.assetBundleVariant = string.Empty;
            }
        }

        // Ensure all player-only bootstrap scenes are included in the player build.
        // They are deliberately excluded from MainScenesBundle.
        List<string> missingPlayerOnlyScenes = new List<string>();
        List<EditorBuildSettingsScene> buildSettingsScenes =
            new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

        foreach (string playerSceneName in PlayerOnlySceneNames)
        {
            string playerScenePath;
            if (!scenesByName.TryGetValue(playerSceneName, out playerScenePath))
            {
                missingPlayerOnlyScenes.Add(playerSceneName);
                continue;
            }

            bool alreadyInBuildSettings = buildSettingsScenes.Exists(
                scene => string.Equals(scene.path, playerScenePath, StringComparison.OrdinalIgnoreCase));

            if (!alreadyInBuildSettings)
                buildSettingsScenes.Add(new EditorBuildSettingsScene(playerScenePath, true));
        }

        if (missingPlayerOnlyScenes.Count > 0)
        {
            throw new BuildFailedException(
                "Required player-only scenes were not found in Assets: " +
                string.Join(", ", missingPlayerOnlyScenes.ToArray()));
        }

        EditorBuildSettings.scenes = buildSettingsScenes.ToArray();

        List<AssetBundleBuild> builds = new List<AssetBundleBuild>();
        List<string> includedPaths = new List<string>();
        List<string> missingNames = new List<string>();

        foreach (string sceneName in SceneNames)
        {
            string scenePath;
            if (!scenesByName.TryGetValue(sceneName, out scenePath))
            {
                missingNames.Add(sceneName);
                continue;
            }

            AssetImporter importer = AssetImporter.GetAtPath(scenePath);
            if (importer == null)
                throw new BuildFailedException("No AssetImporter found for scene: " + scenePath);

            importer.assetBundleName = BundleName;
            importer.assetBundleVariant = string.Empty;
            includedPaths.Add(scenePath);
        }

        AssetDatabase.RemoveUnusedAssetBundleNames();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (includedPaths.Count == 0)
            throw new BuildFailedException(
                "No configured scenes were found. Scene bundle was not built.");

        if (!Directory.Exists(outputDirectory))
            Directory.CreateDirectory(outputDirectory);

        AssetBundleBuild sceneBuild = new AssetBundleBuild();
        sceneBuild.assetBundleName = BundleName;
        sceneBuild.assetNames = includedPaths.ToArray();
        builds.Add(sceneBuild);

        BuildAssetBundleOptions options =
            BuildAssetBundleOptions.ChunkBasedCompression |
            BuildAssetBundleOptions.StrictMode;

        AssetBundleManifest manifest = BuildPipeline.BuildAssetBundles(
            outputDirectory,
            builds.ToArray(),
            options,
            target);

        if (manifest == null)
            throw new BuildFailedException(
                "BuildPipeline.BuildAssetBundles returned null for " + target + ".");

        string reportPath = Path.Combine(outputDirectory, "scene_bundle_report.txt");
        File.WriteAllLines(reportPath, new[]
        {
            "Bundle: " + BundleName,
            "Target: " + target,
            "Output directory: " + Path.GetFullPath(outputDirectory),
            "Included scenes: " + includedPaths.Count,
            "Player-only scenes (automatically added to Build Settings): " + string.Join(", ", PlayerOnlySceneNames),
            ""
        }.Concat(includedPaths).Concat(new[]
        {
            "",
            "Missing configured scene names (not found in Assets): " + missingNames.Count
        }).Concat(missingNames).ToArray());

        AssetDatabase.Refresh();

        Debug.Log("[SceneBundleMaker] Built " + BundleName + " for " + target +
            ". Included " + includedPaths.Count + " scenes. Output: " +
            Path.GetFullPath(outputDirectory));

        if (missingNames.Count > 0)
            Debug.LogWarning("[SceneBundleMaker] These configured scenes were not found " +
                "and were skipped: " + string.Join(", ", missingNames.ToArray()));
    }

    [MenuItem("Tools/CWK/Build/Clear Scene Bundle Assignments")]
    public static void ClearSceneBundleAssignments()
    {
        string[] guids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets" });
        int changed = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            AssetImporter importer = AssetImporter.GetAtPath(path);
            if (importer != null &&
                string.Equals(importer.assetBundleName, BundleName, StringComparison.OrdinalIgnoreCase))
            {
                importer.assetBundleName = string.Empty;
                importer.assetBundleVariant = string.Empty;
                changed++;
            }
        }

        AssetDatabase.RemoveUnusedAssetBundleNames();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[SceneBundleMaker] Cleared " + changed + " scene bundle assignments.");
    }
}
#endif
