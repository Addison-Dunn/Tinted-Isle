using System;
using UnityEngine;

[Serializable]
public class MoistureChange : Effect
{
    public override void OnEffectApplied()
    {
        _plot.ChangeMoisture(_action.MoistureChange);
        _component.RemoveEffect();
    }

    public override void OnGrowth()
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
