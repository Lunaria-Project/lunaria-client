#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.UI;

namespace Lunaria
{
    [CustomEditor(typeof(SimpleGauge), true)]
    [CanEditMultipleObjects]
    public class SimpleGaugeEditor : SliderEditor
    {
        private SerializedProperty _valueTextsProperty;
        private SerializedProperty _textFormatTypeProperty;

        protected override void OnEnable()
        {
            base.OnEnable();
            _valueTextsProperty = serializedObject.FindProperty("_valueTexts");
            _textFormatTypeProperty = serializedObject.FindProperty("_textFormatType");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUILayout.Space();
            serializedObject.Update();
            EditorGUILayout.PropertyField(_valueTextsProperty);
            EditorGUILayout.PropertyField(_textFormatTypeProperty);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif
