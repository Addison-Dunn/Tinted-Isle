using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(EffectShape))]
public class EffectShapePropertyDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        EditorGUILayout.PropertyField(property.FindPropertyRelative("shapes"));
        //EditorGUILayout.PropertyField(property.FindPropertyRelative("shapeMasks"));   frick this thing for now

        EditorGUILayout.Space(10f);
        var indent = EditorGUI.indentLevel;
        EditorGUI.indentLevel = 1;
        EditorGUILayout.PropertyField(property.FindPropertyRelative("filterForCrops"));

        SerializedProperty colorFilterBool = property.FindPropertyRelative("filterForColor");
        EditorGUILayout.PropertyField(colorFilterBool);
        if (colorFilterBool.boolValue)
        {
            SerializedProperty sameColorBool = property.FindPropertyRelative("sameColorAsSource");
            EditorGUILayout.PropertyField(sameColorBool);
            if (!sameColorBool.boolValue)
            {
                EditorGUILayout.PropertyField(property.FindPropertyRelative("_colorsToFilterFor"));
            }
        }

        SerializedProperty tierFilterBool = property.FindPropertyRelative("filterForTier");
        EditorGUILayout.PropertyField(tierFilterBool);
        if (tierFilterBool.boolValue)
        {
            EditorGUILayout.PropertyField(property.FindPropertyRelative("tierToFilterFor"));
        }

        SerializedProperty randomInShapeBool = property.FindPropertyRelative("randomInShape");
        EditorGUILayout.PropertyField(randomInShapeBool);
        if (randomInShapeBool.boolValue)
        {
            EditorGUILayout.PropertyField(property.FindPropertyRelative("howManyRandom"));
        }
        EditorGUI.indentLevel = indent;
        EditorGUI.EndProperty();
    }
}
