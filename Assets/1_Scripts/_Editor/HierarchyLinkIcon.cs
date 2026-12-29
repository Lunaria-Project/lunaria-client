#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>컴포넌트 필드에 연결된 오브젝트를 하이어라키 창에 링크 아이콘으로 표시하고, 누르면 연결한 컴포넌트 목록을 띄움</summary>
[InitializeOnLoad]
public static class HierarchyLinkIcon
{
    private class LinkInfo
    {
        public readonly GUIContent Content = new();
        public readonly List<(MonoBehaviour Behaviour, string Label)> Links = new();
    }

    private const float IconSize = 12f;
    private const float PrefabArrowWidth = 16f; // 프리팹 인스턴스의 열기 화살표와 겹치지 않도록 비워두는 폭
    private const double CollectInterval = 0.5;
    private const string IconName = "Linked";
    private const BindingFlags FieldFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    private static readonly Color IconColor = new(0.35f, 0.7f, 1f);
    private static readonly Assembly ProjectAssembly = typeof(HierarchyLinkIcon).Assembly;
    private static readonly Dictionary<int, LinkInfo> LinkInfos = new();
    private static readonly Dictionary<Type, HashSet<string>> ProjectFieldNames = new();

    private static PrefabStage _collectedStage;
    private static bool _isDirty = true;
    private static double _nextCollectTime;

    static HierarchyLinkIcon()
    {
        EditorApplication.hierarchyWindowItemOnGUI += OnHierarchyItemGUI;
        EditorApplication.update += OnUpdate;
        EditorApplication.hierarchyChanged += SetDirty;
        Undo.undoRedoPerformed += SetDirty;
        ObjectChangeEvents.changesPublished += OnChangesPublished;
    }

    private static void SetDirty()
    {
        _isDirty = true;
    }

    private static void OnChangesPublished(ref ObjectChangeEventStream stream)
    {
        SetDirty();
    }

    private static void OnUpdate()
    {
        var stage = PrefabStageUtility.GetCurrentPrefabStage();
        var isStageChanged = stage != _collectedStage;
        if (!isStageChanged && !_isDirty) return;
        if (!isStageChanged && EditorApplication.timeSinceStartup < _nextCollectTime) return;

        _collectedStage = stage;
        _isDirty = false;
        CollectLinks(stage);
        _nextCollectTime = EditorApplication.timeSinceStartup + CollectInterval;
        EditorApplication.RepaintHierarchyWindow();
    }

    private static void CollectLinks(PrefabStage stage)
    {
        LinkInfos.Clear();

        var behaviours = stage != null
            ? stage.prefabContentsRoot.GetComponentsInChildren<MonoBehaviour>(true)
            : Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (var behaviour in behaviours)
        {
            // 스크립트가 유실된 컴포넌트는 null로 들어옴
            if (behaviour == null) continue;

            CollectLinks(behaviour);
        }
    }

    private static void CollectLinks(MonoBehaviour behaviour)
    {
        var type = behaviour.GetType();
        var fieldNames = GetProjectFieldNames(type);
        if (fieldNames.Count == 0) return;

        using var serializedObject = new SerializedObject(behaviour);
        using var property = serializedObject.GetIterator();
        var enterChildren = true;
        while (property.NextVisible(enterChildren))
        {
            // Unity나 플러그인의 부모 클래스가 선언한 필드는 하위까지 건너뜀
            if (property.depth == 0 && !fieldNames.Contains(property.name))
            {
                enterChildren = false;
                continue;
            }

            enterChildren = property.propertyType is SerializedPropertyType.Generic or SerializedPropertyType.ManagedReference;
            if (property.propertyType != SerializedPropertyType.ObjectReference) continue;

            var target = property.objectReferenceValue switch
            {
                GameObject gameObject => gameObject,
                Component component => component.gameObject,
                _ => null,
            };
            if (target == null || target == behaviour.gameObject || EditorUtility.IsPersistent(target)) continue;

            var instanceId = target.GetInstanceID();
            if (!LinkInfos.TryGetValue(instanceId, out var linkInfo))
            {
                linkInfo = new LinkInfo();
                LinkInfos.Add(instanceId, linkInfo);
            }

            var label = $"{type.Name}.{property.propertyPath.Replace(".Array.data[", "[")}   ({behaviour.name})";
            linkInfo.Content.tooltip += linkInfo.Links.Count == 0 ? label : $"\n{label}";
            linkInfo.Links.Add((behaviour, label));
        }
    }

    /// <summary>프로젝트 스크립트가 직접 선언한 필드 이름 (상속받은 프로젝트 클래스 포함)</summary>
    private static HashSet<string> GetProjectFieldNames(Type type)
    {
        if (ProjectFieldNames.TryGetValue(type, out var fieldNames)) return fieldNames;

        fieldNames = new HashSet<string>();
        for (var current = type; current != null; current = current.BaseType)
        {
            if (current.Assembly != ProjectAssembly) continue;

            foreach (var field in current.GetFields(FieldFlags))
            {
                fieldNames.Add(field.Name);
            }
        }

        ProjectFieldNames.Add(type, fieldNames);
        return fieldNames;
    }

    private static void OnHierarchyItemGUI(int instanceId, Rect selectionRect)
    {
        if (!LinkInfos.TryGetValue(instanceId, out var linkInfo)) return;

        var iconRect = new Rect(
            selectionRect.xMax - PrefabArrowWidth - IconSize,
            selectionRect.center.y - IconSize / 2f,
            IconSize,
            IconSize);
        GUI.DrawTexture(iconRect, EditorGUIUtility.IconContent(IconName).image, ScaleMode.ScaleToFit, true, 0f, IconColor, 0f, 0f);
        if (GUI.Button(iconRect, linkInfo.Content, GUIStyle.none))
        {
            ShowLinkMenu(iconRect, linkInfo);
        }
    }

    private static void ShowLinkMenu(Rect iconRect, LinkInfo linkInfo)
    {
        var menu = new GenericMenu { allowDuplicateNames = true };
        foreach (var (behaviour, label) in linkInfo.Links)
        {
            // GenericMenu는 /를 하위 메뉴 구분자로 처리하므로 모양이 같은 다른 문자로 교체
            menu.AddItem(new GUIContent(label.Replace('/', '∕')), false, () => SelectBehaviour(behaviour));
        }

        menu.DropDown(iconRect);
    }

    private static void SelectBehaviour(MonoBehaviour behaviour)
    {
        // 메뉴가 떠 있는 동안 삭제됐을 수 있음
        if (behaviour == null) return;

        Selection.activeGameObject = behaviour.gameObject;
        EditorGUIUtility.PingObject(behaviour.gameObject);
    }
}
#endif
