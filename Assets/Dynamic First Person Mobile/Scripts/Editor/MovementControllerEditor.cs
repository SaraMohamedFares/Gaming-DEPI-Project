
using UnityEditor;
using FirstPersonMobileTools.DynamicFirstPerson;

[CustomEditor(typeof(MovementController))]
public class MovementControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.Space(10f);
        EditorGUILayout.LabelField("Joystick Settings", EditorStyles.boldLabel);
        DrawProperty("m_Joystick");

        EditorGUILayout.Space(10f);
        EditorGUILayout.LabelField("Movement Settings", EditorStyles.boldLabel);
        DrawProperty("m_WalkSpeed");
        DrawProperty("m_Acceleration");

        EditorGUILayout.Space(10f);
        EditorGUILayout.LabelField("Gravity Settings", EditorStyles.boldLabel);
        DrawProperty("m_Gravity");

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawProperty(string propertyName)
    {
        SerializedProperty property = serializedObject.FindProperty(propertyName);

        if (property != null)
        {
            EditorGUILayout.PropertyField(property);
        }
        else
        {
            EditorGUILayout.HelpBox(
                "Property not found: " + propertyName,
                MessageType.Warning
            );
        }
    }
}