#if UNITY_EDITOR
using System.Collections.Generic;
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
    }

    private static bool BuildAssetBundles(BuildTarget target)
    {
        // 0. Warn if any bundle depends on another bundle (dependencies are loaded via manifest at runtime)
        WarnAssetBundleDependencies();

        // 1. Build index first
        AssetBundleManager.BuildIndex();

        // 2. Ensure output directory exists
        if (!Directory.Exists(StreamingAssetBundlePath))
        {
            Directory.CreateDirectory(StreamingAssetBundlePath);
        }

        // 3. Build asset bundles
        var manifest = BuildPipeline.BuildAssetBundles(
            StreamingAssetBundlePath,
            BuildAssetBundleOptions.ChunkBasedCompression,
            target);
        if (manifest == null)
        {
            LogManager.LogError($"[AssetBundle] Build: 번들 빌드 실패 (target={target})");
            return false;
        }

        // 4. Copy index file to StreamingAssets
        CopyIndexToStreamingAssets();

        // 5. Pack JSON data into a single binary file in StreamingAssets
        if (!CreateGameDataArchive()) return false;

        AssetDatabase.Refresh();
        Debug.Log($"AssetBundles built to: {StreamingAssetBundlePath}");
        return true;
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

    private static void WarnAssetBundleDependencies()
    {
        var warningLines = new List<string>();
        var bundleNames = AssetDatabase.GetAllAssetBundleNames();
        try
        {
            for (var i = 0; i < bundleNames.Length; i++)
            {
                var bundleName = bundleNames.GetAt(i);
                EditorUtility.DisplayProgressBar("AssetBundle 의존성 검사", bundleName, (float)i / bundleNames.Length);
                foreach (var dependency in AssetBundleDependencyUtil.Collect(bundleName))
                {
                    warningLines.Add($"{bundleName} → {dependency.DependencyBundleName} : {dependency.DependencyPath} (참조 {dependency.ReferencerPaths.Count}개)");
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        if (warningLines.Count == 0) return;

        LogManager.LogWarning($"[AssetBundle] Build: 다른 번들을 참조하는 리소스 {warningLines.Count}건\n{string.Join("\n", warningLines)}");
    }

    private static bool CreateGameDataArchive()
    {
        var jsonTexts = JsonDataLoader.LoadJsonTexts();
        if (jsonTexts.Count == 0)
        {
            LogManager.LogError("[GameDataArchive] Create: 묶을 JSON 데이터가 없음");
            return false;
        }

        // 이전 빌드의 JSON이 남지 않도록 비우고 새로 만든다
        if (Directory.Exists(GameDataArchive.DirectoryPath))
        {
            Directory.Delete(GameDataArchive.DirectoryPath, true);
        }

        Directory.CreateDirectory(GameDataArchive.DirectoryPath);
        GameDataArchive.Write(GameDataArchive.FilePath, jsonTexts);
        LogManager.Log($"[GameDataArchive] Create: JSON {jsonTexts.Count}개 (path={GameDataArchive.FilePath})");
        return true;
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