using System;
using UnityEngine;

[Serializable]
public class MoistureChange : Effect
{
    public override EffectType Type => EffectType.Moisture;

    public override void OnBeforeMovement()
    {

    }

    public override void OnEffectApplied()
    {
        _plot.ChangeMoisture(_action.MoistureChange);
        DestroySelf();
    }

    public override void OnGrowth()
    {

    }

    public override void OnHarvest()
    {

    }

    public override void OnMovement()
    {

    }

    public override void OnRemoval()
    {

    }

    public override void OnStackAdded()
    {

    }

    public override void OnStackRemoved()
    {

    }
}
