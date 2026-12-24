#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// 선택한 플랫폼을 순서대로 빌드한다. (플랫폼 스위치 → 번들 빌드 → 플레이어 빌드 → StreamingAssets 정리)
/// 플랫폼 스위치 후 도메인 리로드로 실행이 끊기므로, 진행 상태를 SessionState에 저장하고 이어서 진행한다.
/// </summary>
public static partial class LunariaMenu
{
    private const string BuildDirectoryKey = "Lunaria.Build.Directory";
    private const string BuildNameKey = "Lunaria.Build.Name";
    private const string RemainingBuildTargetsKey = "Lunaria.Build.RemainingTargets";
    private const string ReturnToMacKey = "Lunaria.Build.ReturnToMac";
    private const char BuildTargetSeparator = ',';

    // 빌드가 끝나면 macOS 플랫폼으로 돌아오도록 Mac을 마지막에 빌드한다
    private static readonly BuildTarget[] AllBuildTargets =
    {
        BuildTarget.StandaloneWindows64,
        BuildTarget.StandaloneOSX,
    };

    // 빌드할 때만 생성되는 폴더
    private static readonly string[] GeneratedStreamingFolderNames = { "AssetBundles", "data" };

    [MenuItem("Lunaria/Build/Build All Platforms")]
    private static void BuildAllPlatforms()
    {
        StartBuild(true, AllBuildTargets);
    }

    [MenuItem("Lunaria/Build/Build Mac")]
    private static void BuildMac()
    {
        StartBuild(false, BuildTarget.StandaloneOSX);
    }

    [MenuItem("Lunaria/Build/Build Windows")]
    private static void BuildWindows()
    {
        StartBuild(false, BuildTarget.StandaloneWindows64);
    }

    private static void StartBuild(bool returnToMac, params BuildTarget[] targets)
    {
        if (!string.IsNullOrEmpty(SessionState.GetString(RemainingBuildTargetsKey, string.Empty)))
        {
            EditorUtility.DisplayDialog("빌드", "이미 빌드가 진행 중입니다.", "확인");
            return;
        }

        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("빌드", "플레이 모드를 종료한 뒤 빌드해주세요.", "확인");
            return;
        }

        foreach (var target in targets)
        {
            if (BuildPipeline.IsBuildTargetSupported(BuildPipeline.GetBuildTargetGroup(target), target)) continue;

            EditorUtility.DisplayDialog("빌드", $"{GetPlatformName(target)} 빌드 모듈이 설치되어 있지 않습니다.", "확인");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var selectedPath = EditorUtility.SaveFilePanel(
            "빌드 이름과 경로 선택",
            EditorPrefs.GetString(BuildDirectoryKey, string.Empty),
            EditorPrefs.GetString(BuildNameKey, PlayerSettings.productName),
            string.Empty);
        if (string.IsNullOrEmpty(selectedPath)) return;

        var directory = Path.GetDirectoryName(selectedPath);
        var buildName = Path.GetFileName(selectedPath);
        var existingFolders = targets
            .Select(target => GetBuildFolderPath(directory, buildName, target))
            .Where(Directory.Exists)
            .ToArray();
        if (existingFolders.Length > 0)
        {
            var message = $"이미 있는 빌드를 덮어씁니다.\n\n{string.Join("\n", existingFolders)}";
            if (!EditorUtility.DisplayDialog("빌드", message, "덮어쓰기", "취소")) return;
        }

        EditorPrefs.SetString(BuildDirectoryKey, directory);
        EditorPrefs.SetString(BuildNameKey, buildName);

        SessionState.SetBool(ReturnToMacKey, returnToMac);
        SaveRemainingBuildTargets(targets);
        EditorApplication.update += UpdateBuild;
    }

    [InitializeOnLoadMethod]
    private static void ResumeBuildAfterReload()
    {
        if (string.IsNullOrEmpty(SessionState.GetString(RemainingBuildTargetsKey, string.Empty))) return;
        EditorApplication.update += UpdateBuild;
    }

    private static void UpdateBuild()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;

        // 빌드 도중 다시 호출되지 않도록 해제하고, 남은 작업이 있으면 다시 등록한다
        EditorApplication.update -= UpdateBuild;

        var remainingTargets = SessionState.GetString(RemainingBuildTargetsKey, string.Empty)
            .Split(BuildTargetSeparator)
            .Select(Enum.Parse<BuildTarget>)
            .ToList();
        var target = remainingTargets.First();
        try
        {
            if (EditorUserBuildSettings.activeBuildTarget != target)
            {
                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(target), target))
                {
                    FinishBuild($"{GetPlatformName(target)} 플랫폼으로 전환하지 못했습니다.");
                    return;
                }

                EditorApplication.update += UpdateBuild;
                return;
            }

            // 다른 플랫폼 번들이 섞이지 않도록 비우고 새로 만든다
            DeleteGeneratedStreamingAssets();
            if (!BuildAssetBundles(target))
            {
                FinishBuild($"{GetPlatformName(target)} 번들 빌드에 실패했습니다.");
                return;
            }

            if (!BuildPlayer(target))
            {
                FinishBuild($"{GetPlatformName(target)} 플레이어 빌드에 실패했습니다.");
                return;
            }
        }
        catch (Exception e)
        {
            LogManager.LogException(e);
            FinishBuild($"{GetPlatformName(target)} 빌드 중 예외가 발생했습니다.\n{e.Message}");
            return;
        }

        remainingTargets.Remove(target);
        if (remainingTargets.Count == 0)
        {
            FinishBuild();
            return;
        }

        SaveRemainingBuildTargets(remainingTargets);
        EditorApplication.update += UpdateBuild;
    }

    private static bool BuildPlayer(BuildTarget target)
    {
        var folderPath = GetBuildFolderPath(EditorPrefs.GetString(BuildDirectoryKey), EditorPrefs.GetString(BuildNameKey), target);
        Directory.CreateDirectory(folderPath);

        var extension = target is BuildTarget.StandaloneOSX ? "app" : "exe";
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
            locationPathName = Path.Combine(folderPath, $"{PlayerSettings.productName}.{extension}"),
            targetGroup = BuildPipeline.GetBuildTargetGroup(target),
            target = target,
            options = EditorUserBuildSettings.development ? BuildOptions.Development : BuildOptions.None,
        });
        return report.summary.result == BuildResult.Succeeded;
    }

    private static void FinishBuild(string errorMessage = null)
    {
        SessionState.EraseString(RemainingBuildTargetsKey);
        DeleteGeneratedStreamingAssets();

        // 중간에 실패해도 macOS 플랫폼으로 돌아온다
        if (SessionState.GetBool(ReturnToMacKey, false) && EditorUserBuildSettings.activeBuildTarget is not BuildTarget.StandaloneOSX)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneOSX);
        }

        if (!string.IsNullOrEmpty(errorMessage))
        {
            LogManager.LogError($"[Build] Finish: {errorMessage}");
            EditorUtility.DisplayDialog("빌드 실패", $"{errorMessage}\n자세한 내용은 콘솔을 확인해주세요.", "확인");
            return;
        }

        var directory = EditorPrefs.GetString(BuildDirectoryKey);
        LogManager.Log($"[Build] Finish: 빌드 완료 (path={directory})");
        EditorUtility.RevealInFinder(GetBuildFolderPath(directory, EditorPrefs.GetString(BuildNameKey), EditorUserBuildSettings.activeBuildTarget));
        EditorUtility.DisplayDialog("빌드 완료", $"빌드가 끝났습니다.\n{directory}", "확인");
    }

    private static void DeleteGeneratedStreamingAssets()
    {
        var rootPath = Application.streamingAssetsPath;
        if (!Directory.Exists(rootPath)) return;

        foreach (var folderName in GeneratedStreamingFolderNames)
        {
            var folderPath = Path.Combine(rootPath, folderName);
            FileUtil.DeleteFileOrDirectory(folderPath);
            FileUtil.DeleteFileOrDirectory($"{folderPath}.meta");
        }

        // 직접 넣어둔 파일이 있으면 StreamingAssets 폴더는 남긴다
        if (!Directory.EnumerateFileSystemEntries(rootPath).Any())
        {
            FileUtil.DeleteFileOrDirectory(rootPath);
            FileUtil.DeleteFileOrDirectory($"{rootPath}.meta");
        }

        AssetDatabase.Refresh();
    }

    private static void SaveRemainingBuildTargets(IEnumerable<BuildTarget> targets)
    {
        SessionState.SetString(RemainingBuildTargetsKey, string.Join(BuildTargetSeparator, targets));
    }

    private static string GetBuildFolderPath(string directory, string buildName, BuildTarget target)
    {
        return Path.Combine(directory, $"{buildName}_{GetPlatformName(target)}");
    }

    private static string GetPlatformName(BuildTarget target)
    {
        return target switch
        {
            BuildTarget.StandaloneOSX       => "Mac",
            BuildTarget.StandaloneWindows64 => "Windows",
            _                               => target.ToString(),
        };
    }
}
#endif
