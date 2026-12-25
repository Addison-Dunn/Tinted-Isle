using System;
using UnityEngine;

public enum ActionType
{
    Growth,
    Moisture,
    Value,
    Spread,
    Stage,
    MoveLimit,
    Geode,
    Overgrowth,
}

public enum EffectTarget
{
    Plant,
    Plot
}

[Serializable]
public class EffectAction
{
    public ActionType Type;

    public float GrowthChange;
    public int MoistureChange;
    public int ValueChange;
    public int StageChange;
    public int MoveLimit;
    public int GeodeLifespan;
    public int OvergrowthLifespan;
    public EffectTarget AttachEffectTo;
}