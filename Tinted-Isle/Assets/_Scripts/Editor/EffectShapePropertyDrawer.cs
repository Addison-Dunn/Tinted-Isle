using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(EffectShape))]
public class EffectShapePropertyDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        EditorGUILayout.PropertyField(property.FindPropertyRelative("_shapes"));
        //EditorGUILayout.PropertyField(property.FindPropertyRelative("_shapeMasks"));   frick this thing for now

        EditorGUILayout.Space(10f);
        var indent = EditorGUI.indentLevel;
        EditorGUI.indentLevel = 1;
        EditorGUILayout.PropertyField(property.FindPropertyRelative("_filterForCrops"));

        SerializedProperty colorFilterBool = property.FindPropertyRelative("_filterForColor");
        EditorGUILayout.PropertyField(colorFilterBool);
        if (colorFilterBool.boolValue)
        {
            SerializedProperty sameColorBool = property.FindPropertyRelative("_sameColorAsSource");
            SerializedProperty oppositeColorBool = property.FindPropertyRelative("_everyColorOtherThanSource");
            if (!sameColorBool.boolValue && !oppositeColorBool.boolValue)
            {
                EditorGUILayout.PropertyField(property.FindPropertyRelative("_colorsToFilterFor"));
            }
            if (!oppositeColorBool.boolValue)
            {
                EditorGUILayout.PropertyField(sameColorBool);
            }
            if (!sameColorBool.boolValue)
            {
                EditorGUILayout.PropertyField(oppositeColorBool);
            }
        }

        SerializedProperty tierFilterBool = property.FindPropertyRelative("_filterForTier");
        EditorGUILayout.PropertyField(tierFilterBool);
        if (tierFilterBool.boolValue)
        {
            EditorGUILayout.PropertyField(property.FindPropertyRelative("_tierToFilterFor"));
        }

        SerializedProperty randomInShapeBool = property.FindPropertyRelative("_randomInShape");
        EditorGUILayout.PropertyField(randomInShapeBool);
        if (randomInShapeBool.boolValue)
        {
            EditorGUILayout.PropertyField(property.FindPropertyRelative("_howManyRandom"));
        }
        EditorGUI.indentLevel = indent;
        EditorGUI.EndProperty();
    }
}
