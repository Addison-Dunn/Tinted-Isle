using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(EffectShape.BasicShape))]
public class BasicShapePropertyDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        EditorGUILayout.PropertyField(property.FindPropertyRelative("Type"), new GUIContent("Shape Category"));
        int enumIndex = property.FindPropertyRelative("Type").enumValueIndex;

        switch (enumIndex)
        {
            case 1:
                EditorGUILayout.PropertyField(property.FindPropertyRelative("Offset"));
                break;
            case 2:
                EditorGUILayout.PropertyField(property.FindPropertyRelative("Offset"));
                EditorGUILayout.PropertyField(property.FindPropertyRelative("Direction"));
                EditorGUILayout.PropertyField(property.FindPropertyRelative("Steps"));
                break;
            case 3:
            case 4:
            case 5:
                EditorGUILayout.PropertyField(property.FindPropertyRelative("Offset"));
                EditorGUILayout.PropertyField(property.FindPropertyRelative("Steps"));
                break;
            case 6:
                EditorGUILayout.PropertyField(property.FindPropertyRelative("Offset"));
                EditorGUILayout.PropertyField(property.FindPropertyRelative("Steps"));
                EditorGUILayout.PropertyField(property.FindPropertyRelative("Radius"));
                break;
            default:
                break;
        }
        EditorGUILayout.Space(5f);

        EditorGUI.EndProperty();
    }
}
