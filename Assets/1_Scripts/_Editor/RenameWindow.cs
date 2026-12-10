#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public class RenameWindow : EditorWindow
{
    private enum RenameState
    {
        Unchanged,
        Ready,
        Invalid,
        Duplicated,
    }

    private class RenameEntry
    {
        public string Path;
        public string OldName;
        public string NewName;
        public RenameState State;
    }

    private string _find = string.Empty;
    private string _replace = string.Empty;
    private string _prefix = string.Empty;
    private string _suffix = string.Empty;
    private bool _caseSensitive = true;
    private bool _useRegex;
    private Vector2 _scroll;

    private readonly List<RenameEntry> _entries = new List<RenameEntry>();
    private string _regexError;

    [MenuItem("Lunaria/Rename Selected")]
    [MenuItem("Assets/Rename Selected", false, 20)]
    private static void Open()
    {
        GetWindow<RenameWindow>("Rename");
    }

    protected void OnSelectionChange()
    {
        Repaint();
    }

    protected void OnGUI()
    {
        EditorGUILayout.LabelField("Project 창에서 에셋을 여러 개 선택하세요.", EditorStyles.miniLabel);
        EditorGUILayout.Space();

        _find = EditorGUILayout.TextField("Find", _find);
        _replace = EditorGUILayout.TextField("Replace", _replace);
        _prefix = EditorGUILayout.TextField("Prefix", _prefix);
        _suffix = EditorGUILayout.TextField("Suffix", _suffix);

        EditorGUILayout.BeginHorizontal();
        _caseSensitive = EditorGUILayout.ToggleLeft("Case Sensitive", _caseSensitive, GUILayout.Width(120));
        _useRegex = EditorGUILayout.ToggleLeft("Regex", _useRegex, GUILayout.Width(80));
        EditorGUILayout.EndHorizontal();

        BuildEntries();

        if (!string.IsNullOrEmpty(_regexError))
        {
            EditorGUILayout.HelpBox($"Regex 오류: {_regexError}", MessageType.Error);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField($"Preview ({_entries.Count})", EditorStyles.boldLabel);

        _scroll = EditorGUILayout.BeginScrollView(_scroll);
        foreach (var entry in _entries)
        {
            var color = GUI.color;
            switch (entry.State)
            {
                case RenameState.Ready:
                {
                    GUI.color = Color.green;
                    break;
                }
                case RenameState.Invalid:
                case RenameState.Duplicated:
                {
                    GUI.color = Color.red;
                    break;
                }
                default:
                {
                    GUI.color = Color.gray;
                    break;
                }
            }

            var suffix = entry.State switch
            {
                RenameState.Invalid => "  (잘못된 이름)",
                RenameState.Duplicated => "  (이름 중복)",
                _ => string.Empty,
            };
            EditorGUILayout.LabelField($"{entry.OldName}  →  {entry.NewName}{suffix}");
            GUI.color = color;
        }
        EditorGUILayout.EndScrollView();

        var readyCount = 0;
        foreach (var entry in _entries)
        {
            if (entry.State is RenameState.Ready)
            {
                readyCount++;
            }
        }

        EditorGUILayout.Space();
        using (new EditorGUI.DisabledScope(readyCount == 0))
        {
            if (GUILayout.Button($"Rename ({readyCount})", GUILayout.Height(30)))
            {
                OnClickRename();
            }
        }
    }

    private void BuildEntries()
    {
        _entries.Clear();
        _regexError = null;

        Regex regex = null;
        if (!string.IsNullOrEmpty(_find))
        {
            var pattern = _useRegex ? _find : Regex.Escape(_find);
            var options = _caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase;
            try
            {
                regex = new Regex(pattern, options);
            }
            catch (ArgumentException e)
            {
                _regexError = e.Message;
            }
        }

        // 폴더 + 새 이름 기준 중복 검사 (선택된 에셋끼리 / 기존 파일과)
        var takenPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var guid in Selection.assetGUIDs)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            if (string.IsNullOrEmpty(path)) continue;

            var oldName = Path.GetFileNameWithoutExtension(path);
            var newName = regex != null ? regex.Replace(oldName, _useRegex ? _replace : _replace.Replace("$", "$$")) : oldName;
            newName = $"{_prefix}{newName}{_suffix}";

            var entry = new RenameEntry
            {
                Path = path,
                OldName = oldName,
                NewName = newName,
            };

            if (newName == oldName)
            {
                entry.State = RenameState.Unchanged;
            }
            else if (string.IsNullOrWhiteSpace(newName) || newName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                entry.State = RenameState.Invalid;
            }
            else
            {
                var directory = Path.GetDirectoryName(path);
                var newPath = $"{directory}/{newName}{Path.GetExtension(path)}";
                var isCaseOnlyChange = string.Equals(oldName, newName, StringComparison.OrdinalIgnoreCase);
                var exists = !isCaseOnlyChange && (File.Exists(newPath) || Directory.Exists(newPath));
                entry.State = exists || !takenPaths.Add(newPath) ? RenameState.Duplicated : RenameState.Ready;
            }

            _entries.Add(entry);
        }

        _entries.Sort((a, b) => string.CompareOrdinal(a.Path, b.Path));
    }

    private void OnClickRename()
    {
        var successCount = 0;

        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var entry in _entries)
            {
                if (entry.State is not RenameState.Ready) continue;

                var error = AssetDatabase.RenameAsset(entry.Path, entry.NewName);
                if (string.IsNullOrEmpty(error))
                {
                    successCount++;
                }
                else
                {
                    LogManager.LogError($"[Rename] {entry.OldName}: {error}");
                }
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        LogManager.Log($"[Rename] Done: {successCount} renamed");
    }
}
#endif
