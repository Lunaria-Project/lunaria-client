#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.UI;

namespace Lunaria
{
    [CustomEditor(typeof(Button), true)]
    [CanEditMultipleObjects]
    public class LunariaButtonEditor : ButtonEditor
    {
        private SerializedProperty _animationTypeProperty;

        protected override void OnEnable()
        {
            base.OnEnable();
            _animationTypeProperty = serializedObject.FindProperty("_animationType");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUILayout.Space();
            serializedObject.Update();
            EditorGUILayout.PropertyField(_animationTypeProperty);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif
