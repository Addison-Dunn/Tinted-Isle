using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(EffectCondition))]
public class EffectConditionPropertyDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        SerializedProperty conditionEnum = property.FindPropertyRelative("Type");
        EditorGUILayout.PropertyField(conditionEnum, new GUIContent("Condition Category"));
        int enumIndex = conditionEnum.enumValueIndex;

        switch (enumIndex)
        {
            case 1:
                EditorGUILayout.PropertyField(property.FindPropertyRelative("validColors"));
                break;
            case 2:
                EditorGUILayout.PropertyField(property.FindPropertyRelative("validMoisture"));
                break;
            case 3:
                EditorGUILayout.PropertyField(property.FindPropertyRelative("chance"));
                break;
            case 4:
                EditorGUILayout.PropertyField(property.FindPropertyRelative("validGrowth"));
                EditorGUILayout.PropertyField(property.FindPropertyRelative("validGrowthOrHigher"));
                break;
            default:
                break;
        }
    }
}
