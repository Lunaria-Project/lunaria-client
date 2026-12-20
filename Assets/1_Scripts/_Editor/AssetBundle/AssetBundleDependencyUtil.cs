#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

public static class AssetBundleDependencyUtil
{
    /// <summary>모든 번들이 공용으로 참조할 수 있는 번들 (의존성 검사 예외)</summary>
    private const string CommonBundleName = "common";

    public class CrossBundleDependency
    {
        public string DependencyPath;
        public string DependencyBundleName;
        public readonly List<string> ReferencerPaths = new();
    }

    /// <summary>bundleName 번들의 에셋이 참조하는, 다른 번들에 속한 리소스 목록</summary>
    public static List<CrossBundleDependency> Collect(string bundleName)
    {
        return Collect(bundleName, AssetDatabase.GetAssetPathsFromAssetBundle(bundleName));
    }

    public static List<CrossBundleDependency> Collect(string bundleName, string[] assetPaths)
    {
        var dependencyByPath = new Dictionary<string, CrossBundleDependency>();
        foreach (var assetPath in assetPaths)
        {
            foreach (var dependencyPath in AssetDatabase.GetDependencies(assetPath, true))
            {
                var dependencyBundleName = AssetDatabase.GetImplicitAssetBundleName(dependencyPath);
                if (string.IsNullOrEmpty(dependencyBundleName)) continue;
                if (dependencyBundleName == bundleName) continue;
                if (dependencyBundleName == CommonBundleName) continue;

                if (!dependencyByPath.TryGetValue(dependencyPath, out var dependency))
                {
                    dependency = new CrossBundleDependency
                    {
                        DependencyPath = dependencyPath,
                        DependencyBundleName = dependencyBundleName,
                    };
                    dependencyByPath.Add(dependencyPath, dependency);
                }
                dependency.ReferencerPaths.Add(assetPath);
            }
        }

        return dependencyByPath.Values
            .OrderBy(dependency => dependency.DependencyBundleName)
            .ThenBy(dependency => dependency.DependencyPath)
            .ToList();
    }
}
#endif
