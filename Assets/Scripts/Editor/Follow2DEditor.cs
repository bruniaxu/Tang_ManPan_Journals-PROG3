using UnityEditor;

[CustomEditor(typeof(Follow2D))]
[CanEditMultipleObjects]
public class Follow2DEditor : Editor
{
    private SerializedProperty useCurrentOffset;

    private void OnEnable()
    {
        useCurrentOffset = serializedObject.FindProperty("useCurrentOffset");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SerializedProperty property = serializedObject.GetIterator();

        bool enterChildren = true;

        while(property.NextVisible(enterChildren))
        {
            enterChildren = false;

            if (property.name == $"<{nameof(Follow2D.FollowOffset)}>k__BackingField" &&
                useCurrentOffset.boolValue &&
                !useCurrentOffset.hasMultipleDifferentValues)
            {
                continue;
            }

            using (new EditorGUI.DisabledScope(property.name == "m_Script"))
            {
                EditorGUILayout.PropertyField(property, true);
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
