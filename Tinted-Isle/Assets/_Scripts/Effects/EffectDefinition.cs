using System;
using UnityEngine;

//[CreateAssetMenu(menuName = "EffectDef Definition")]
[System.Serializable]
public struct EffectDefinition
{
    public string Name;
    public bool CanStack;
    public int BaseRange; // This value will likely have a use in the future, but not yet, so I'm hiding it
    [Header("Shape")]
    public EffectShape Shape;
    [Header("Condition")]
    public EffectCondition Condition;
    [Header("Action")]
    public EffectAction Action;
}
