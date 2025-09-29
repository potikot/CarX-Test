using UnityEditor;

namespace CarXTest.Editor
{
    [CustomEditor(typeof(MonsterConfigSO))]
    public class MonsterConfigSOEditor : UnityEditor.Editor
    {
        private SerializedProperty m_movementConfigProp;

        private void OnEnable()
        {
            m_movementConfigProp = serializedObject.FindProperty("Movement");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (m_movementConfigProp.objectReferenceValue == null)
                return;
            
            EditorGUILayout.Space(10f);
            EditorGUILayout.LabelField("Movement Options", EditorStyles.boldLabel);

            if (m_movementConfigProp.objectReferenceValue is CircularMonsterMovementConfigSO)
            {
                EditorGUILayout.LabelField("Note: Speed is angular (angles per second)", EditorStyles.boldLabel);
                EditorGUILayout.Space(2f);
            }

            serializedObject.Update();
            UnityEditor.Editor editor = CreateEditor(m_movementConfigProp.objectReferenceValue);
            editor.OnInspectorGUI();

            serializedObject.ApplyModifiedProperties();
        }
    }

}