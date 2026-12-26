using System;
using UnityEngine;

[Serializable]
public struct EffectAction
{
    [Tooltip("The identifier used to determine which effects are considered the same.\nRequired for effects that stack.")]
    public string ID;
    public ActionType Type;

    public float GrowthChange;
    public int MoistureChange;
    public int ValueChange;
    public int StageChange;
    public int MoveLimit;
    public int GeodeLifespan;
    public int OvergrowthLifespan;
}