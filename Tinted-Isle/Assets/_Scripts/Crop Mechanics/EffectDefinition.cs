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

[Serializable]
public struct EffectDefinition
{
    public bool CanStack;
    [HideInInspector] public int BaseRange; // This value will likely have a use in the future, but not yet, so I'm hiding it
    public EffectShape Shape;
    public EffectCondition Condition;
    public EffectAction Action;
    public Effect Action_Test;
    public ActivationType Activation;
    public EffectCategory Category;
    public bool CanApplyToPreviouslyAffected;
    public bool RemoveOutOfRange;
    public bool FollowPlantWhenMoved;
    public bool RemoveWhenConditionLost;

    public static EffectDefinition Empty;
}