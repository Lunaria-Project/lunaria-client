#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>번들 폴더나 번들에 속한 프리팹 선택 시 인스펙터 헤더 아래에 다른 번들 의존성을 표시</summary>
[InitializeOnLoad]
public static class AssetBundleDependencyInspector
{
    private const string PrefabExtension = ".prefab";
    private const float ReferencerIndent = 16f;
    private const float RefreshButtonWidth = 70f;
    private const float DependencySpacing = 2f;

    private static string _cachedAssetPath;
    private static string _cachedBundleName;
    private static List<AssetBundleDependencyUtil.CrossBundleDependency> _cachedDependencies;
    private static GUIStyle _errorLabelStyle;

    static AssetBundleDependencyInspector()
    {
        Editor.finishedDefaultHeaderGUI += OnFinishedDefaultHeaderGUI;
    }

    private static void OnFinishedDefaultHeaderGUI(Editor editor)
    {
        if (editor.targets.Length != 1) return;

        var assetPath = AssetDatabase.GetAssetPath(editor.target);
        var isFolder = editor.target is DefaultAsset && AssetDatabase.IsValidFolder(assetPath);
        // 프리팹은 GameObject 에디터와 임포터 에디터가 함께 그려질 수 있어 임포터 쪽에만 표시
        var isPrefab = editor.target is AssetImporter && assetPath.EndsWith(PrefabExtension);
        if (!isFolder && !isPrefab) return;

        var bundleName = isFolder
            ? AssetImporter.GetAtPath(assetPath).assetBundleName
            : AssetDatabase.GetImplicitAssetBundleName(assetPath);
        if (string.IsNullOrEmpty(bundleName)) return;

        var needsCollect = _cachedAssetPath != assetPath || _cachedBundleName != bundleName;

        _errorLabelStyle ??= new GUIStyle(EditorStyles.label)
        {
            normal = { textColor = Color.red },
            wordWrap = true,
        };

        EditorGUILayout.Space();
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField($"[번들 의존성] {bundleName}", EditorStyles.boldLabel);
        if (GUILayout.Button("새로고침", GUILayout.Width(RefreshButtonWidth)))
        {
            needsCollect = true;
        }
        EditorGUILayout.EndHorizontal();

        if (needsCollect)
        {
            _cachedAssetPath = assetPath;
            _cachedBundleName = bundleName;
            _cachedDependencies = isFolder
                ? AssetBundleDependencyUtil.Collect(bundleName)
                : AssetBundleDependencyUtil.Collect(bundleName, new[] { assetPath });
        }

        if (_cachedDependencies.Count == 0)
        {
            EditorGUILayout.LabelField("다른 번들 의존성 없음");
            return;
        }

        var dependencyBundleNames = _cachedDependencies.Select(dependency => dependency.DependencyBundleName).Distinct();
        EditorGUILayout.LabelField($"→ {string.Join(", ", dependencyBundleNames)}", _errorLabelStyle);

        foreach (var dependency in _cachedDependencies)
        {
            EditorGUILayout.Space(DependencySpacing);
            EditorGUILayout.SelectableLabel($"● {dependency.DependencyPath}  ({dependency.DependencyBundleName})", _errorLabelStyle, GUILayout.Height(EditorGUIUtility.singleLineHeight));
            foreach (var referencerPath in dependency.ReferencerPaths)
            {
                if (referencerPath == assetPath) continue;

                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(ReferencerIndent);
                EditorGUILayout.SelectableLabel($"← {referencerPath}", EditorStyles.miniLabel, GUILayout.Height(EditorGUIUtility.singleLineHeight));
                EditorGUILayout.EndHorizontal();
            }
        }
    }
}
#endif
