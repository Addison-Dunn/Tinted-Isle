using System;
using UnityEngine;

public enum ActivationType
{
    Placement,
    Growth,
    Movement,
    BeforeDayStart
}
public enum EffectCategory
{
    Aura,
    Blip,
    Status
}
[System.Serializable]
public struct EffectDefinition
{
    public string Name;
    public bool CanStack;
    [HideInInspector] public int BaseRange; // This value will likely have a use in the future, but not yet, so I'm hiding it
    public EffectShape Shape;
    public EffectCondition Condition;
    public EffectAction Action;
    public ActivationType Activation;
    public EffectCategory Category;
    public bool CanApplyToPreviouslyAffected;
    public bool RemoveOutOfRange;
    public bool RemoveWhenConditionLost;
    public bool EffectStaysWhenPlantIsMoved;

    public static EffectDefinition Empty;
}