/*using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(EffectDefinition))]
public class EffectDefinitionEditor : Editor
{
    SerializedProperty Name;
    SerializedProperty CanStack;
    SerializedProperty Shape;
    SerializedProperty Condition;
    SerializedProperty Action;

    private void OnEnable()
    {
        Name = serializedObject.FindProperty("Name");
        CanStack = serializedObject.FindProperty("CanStack");
        Shape = serializedObject.FindProperty("Shape");
        Condition = serializedObject.FindProperty("Condition");
        Action = serializedObject.FindProperty("Action");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EffectDefinition definition = (EffectDefinition)target;

        EditorGUILayout.PropertyField(Name);
        EditorGUILayout.PropertyField(CanStack);
        EditorGUILayout.PropertyField(Shape);
        

        EditorGUILayout.PropertyField(Condition);
        EditorGUILayout.PropertyField(Action);

        serializedObject.ApplyModifiedProperties();
    }
}*/
