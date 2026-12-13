using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Effect Definition")]
public class EffectDefinition : ScriptableObject
{
    public string Name;
    public bool CanStack;
    [HideInInspector] public int BaseRange = 1; // This value will likely have a use in the future, but not yet, so I'm hiding it
    public EffectShape Shape;
    public EffectCondition Condition;
    public EffectAction Action;
}
