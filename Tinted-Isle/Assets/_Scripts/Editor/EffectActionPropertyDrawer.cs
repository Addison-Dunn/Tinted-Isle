using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(EffectAction))]
public class EffectActionPropertyDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUILayout.PropertyField(property.FindPropertyRelative("ID"));
        SerializedProperty actionEnum = property.FindPropertyRelative("Type");
        EditorGUILayout.PropertyField(actionEnum, new GUIContent("Action Category"));

        int enumIndex = actionEnum.enumValueIndex;
        switch (enumIndex)
        {
            case 0:
                EditorGUILayout.PropertyField(property.FindPropertyRelative("GrowthChange"));
                break;
            case 1:
                EditorGUILayout.PropertyField(property.FindPropertyRelative("MoistureChange"));
                break;
            case 2:
                EditorGUILayout.PropertyField(property.FindPropertyRelative("ValueChange"));
                break;
            case 4:
                EditorGUILayout.PropertyField(property.FindPropertyRelative("StageChange"));
                break;
            case 5:
                EditorGUILayout.PropertyField(property.FindPropertyRelative("MoveLimit"));
                break;
            case 6:
                EditorGUILayout.PropertyField(property.FindPropertyRelative("GeodeLifespan"));
                break;
            case 7:
                EditorGUILayout.PropertyField(property.FindPropertyRelative("OvergrowthLifespan"));
                break;
            default:
                break;
        }
    }
}
