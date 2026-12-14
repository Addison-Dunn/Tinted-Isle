using System;
using UnityEngine;

public enum ActivationType
{
    Update,
    Placement,
    DayStart,
    PlacementAndDayStart,
    Movement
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
    public bool CanApplyToPreviouslyAffected;
    public bool RemoveOutOfRange;

    public static EffectDefinition Empty;
}