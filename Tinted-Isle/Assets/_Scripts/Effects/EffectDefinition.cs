using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Effect Definition")]
public class EffectDefinition : ScriptableObject
{
    public string Name;
    public bool CanStack;
    public int BaseRange = 1;
    public EffectShape Shape;
    public EffectCondition Condition;
    public EffectAction Action;
}
