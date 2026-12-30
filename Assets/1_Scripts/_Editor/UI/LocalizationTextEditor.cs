#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

[CustomEditor(typeof(LocalizationText))]
[CanEditMultipleObjects]
public class LocalizationTextEditor : Editor
{
    private const string LocalizationPath = "data/GameData/Localization.json";
    private const string EmptyKeyLabel = "(없음)";

    private readonly Dictionary<string, string> _koreanTexts = new();
    private readonly AdvancedDropdownState _dropdownState = new();
    private SerializedProperty _keyProperty;

    protected void OnEnable()
    {
        _keyProperty = serializedObject.FindProperty("_key");
        LoadKoreanTexts();
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        DrawKeyDropdown();
        DrawKeyInfo();
        serializedObject.ApplyModifiedProperties();
    }

    private void LoadKoreanTexts()
    {
        _koreanTexts.Clear();

        var path = Path.Combine(JsonDataRepositorySetting.GetRepoPath(), LocalizationPath);
        if (!File.Exists(path)) return;

        var root = JObject.Parse(File.ReadAllText(path));
        var columnNames = ((JObject)root["types"]).Properties().Select(property => property.Name).ToList();
        var keyIndex = columnNames.IndexOf("key");
        var koreanIndex = columnNames.IndexOf("ko");
        foreach (var row in root["rows"])
        {
            var key = row[keyIndex].ToString();
            if (string.IsNullOrEmpty(key)) continue;
            _koreanTexts[key] = row[koreanIndex].ToString();
        }
    }

    private void DrawKeyDropdown()
    {
        var rect = EditorGUILayout.GetControlRect();
        var label = EditorGUI.BeginProperty(rect, new GUIContent("Key"), _keyProperty);
        var buttonRect = EditorGUI.PrefixLabel(rect, label);
        var buttonText = string.IsNullOrEmpty(_keyProperty.stringValue) ? EmptyKeyLabel : _keyProperty.stringValue;

        EditorGUI.showMixedValue = _keyProperty.hasMultipleDifferentValues;
        if (EditorGUI.DropdownButton(buttonRect, new GUIContent(buttonText), FocusType.Keyboard))
        {
            new KeyDropdown(_dropdownState, _koreanTexts, SetKey).Show(buttonRect);
        }
        EditorGUI.showMixedValue = false;
        EditorGUI.EndProperty();
    }

    private void DrawKeyInfo()
    {
        if (_koreanTexts.Count == 0)
        {
            EditorGUILayout.HelpBox($"로컬라이제이션 데이터를 찾을 수 없습니다. ({LocalizationPath})", MessageType.Warning);
            return;
        }

        if (_keyProperty.hasMultipleDifferentValues) return;

        var key = _keyProperty.stringValue;
        if (string.IsNullOrEmpty(key)) return;

        if (_koreanTexts.TryGetValue(key, out var koreanText))
        {
            EditorGUILayout.HelpBox(koreanText, MessageType.None);
        }
        else
        {
            EditorGUILayout.HelpBox($"없는 키입니다: {key}", MessageType.Error);
        }
    }

    private void SetKey(string key)
    {
        if (target == null) return;

        serializedObject.Update();
        _keyProperty.stringValue = key;
        serializedObject.ApplyModifiedProperties();
        Repaint();
    }

    private class KeyDropdown : AdvancedDropdown
    {
        private const char KeySeparator = '.';
        private const float MinWidth = 400f;
        private const float MinHeight = 400f;

        private readonly Dictionary<string, string> _koreanTexts;
        private readonly Action<string> _onSelected;

        public KeyDropdown(AdvancedDropdownState state, Dictionary<string, string> koreanTexts, Action<string> onSelected) : base(state)
        {
            _koreanTexts = koreanTexts;
            _onSelected = onSelected;
            minimumSize = new Vector2(MinWidth, MinHeight);
        }

        protected override AdvancedDropdownItem BuildRoot()
        {
            var root = new AdvancedDropdownItem("Localization Key");
            root.AddChild(new KeyItem(EmptyKeyLabel, string.Empty));

            foreach (var group in _koreanTexts.GroupBy(pair => pair.Key.Split(KeySeparator).First()).OrderBy(group => group.Key))
            {
                var parent = root;
                if (group.Count() > 1)
                {
                    parent = new AdvancedDropdownItem(group.Key);
                    root.AddChild(parent);
                }

                foreach (var (key, koreanText) in group.OrderBy(pair => pair.Key))
                {
                    parent.AddChild(new KeyItem($"{key}  ({koreanText})", key));
                }
            }

            return root;
        }

        protected override void ItemSelected(AdvancedDropdownItem item)
        {
            if (item is KeyItem keyItem)
            {
                _onSelected(keyItem.Key);
            }
        }
    }

    private class KeyItem : AdvancedDropdownItem
    {
        public string Key { get; }

        public KeyItem(string name, string key) : base(name)
        {
            Key = key;
        }
    }
}
#endif
