#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class LunariaMenu
{
    private static string StreamingAssetBundlePath =>
        Path.Combine(Application.streamingAssetsPath, "AssetBundles");

    [MenuItem("Lunaria/AssetBundles/Build AssetBundle Index")]
    private static void BuildIndex()
    {
        AssetBundleManager.BuildIndex();
        CopyIndexToStreamingAssets();
    }

    [MenuItem("Lunaria/AssetBundles/Build AssetBundles")]
    private static void BuildAssetBundles()
    {
        // 1. Build index first
        AssetBundleManager.BuildIndex();

        // 2. Ensure output directory exists
        if (!Directory.Exists(StreamingAssetBundlePath))
        {
            Directory.CreateDirectory(StreamingAssetBundlePath);
        }

        // 3. Build asset bundles
        BuildPipeline.BuildAssetBundles(
            StreamingAssetBundlePath,
            BuildAssetBundleOptions.None,
            EditorUserBuildSettings.activeBuildTarget);

        // 4. Copy index file to StreamingAssets
        CopyIndexToStreamingAssets();

        // 5. Copy JSON data to StreamingAssets
        CopyJsonDataToStreamingAssets();

        AssetDatabase.Refresh();
        Debug.Log($"AssetBundles built to: {StreamingAssetBundlePath}");
    }

    [MenuItem("Lunaria/AssetBundles/Check AssetBundle Index File Size")]
    private static void Check()
    {
        var path = AssetBundleManager.GetIndexFilePath();
        if (!File.Exists(path))
        {
            LogManager.LogError($"Index file not found: {path}");
            return;
        }

        var bytes = File.ReadAllBytes(path);
        LogManager.Log($"Index file size = {bytes.Length} bytes");
    }

    private static void CopyJsonDataToStreamingAssets()
    {
        var srcDir = Path.Combine(JsonDataRepositorySetting.GetRepoPath(), "data");
        var destDir = Path.Combine(Application.streamingAssetsPath, "data");

        if (Directory.Exists(destDir))
        {
            Directory.Delete(destDir, true);
        }

        CopyDirectory(srcDir, destDir);
        Debug.Log($"JSON data copied to: {destDir}");
    }

    private static void CopyDirectory(string srcDir, string destDir)
    {
        Directory.CreateDirectory(destDir);

        foreach (var file in Directory.GetFiles(srcDir))
        {
            if (Path.GetExtension(file) == ".meta") continue;
            var destFile = Path.Combine(destDir, Path.GetFileName(file));
            File.Copy(file, destFile, true);
        }

        foreach (var subDir in Directory.GetDirectories(srcDir))
        {
            var destSubDir = Path.Combine(destDir, Path.GetFileName(subDir));
            CopyDirectory(subDir, destSubDir);
        }
    }

    private static void CopyIndexToStreamingAssets()
    {
        var srcPath = AssetBundleManager.GetIndexFilePath();
        if (!File.Exists(srcPath))
        {
            Debug.LogError($"Index file not found at: {srcPath}");
            return;
        }

        var destDir = Path.Combine(StreamingAssetBundlePath, "0_index");
        if (!Directory.Exists(destDir))
        {
            Directory.CreateDirectory(destDir);
        }

        var destPath = Path.Combine(destDir, "asset_bundle_index.bytes");
        File.Copy(srcPath, destPath, true);
        Debug.Log($"Index file copied to: {destPath}");
    }
}
#endif