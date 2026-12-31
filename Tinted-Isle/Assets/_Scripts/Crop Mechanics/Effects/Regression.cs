using UnityEngine;

public class Regression : Effect
{
    public override EffectType Type => EffectType.Stage;

    public override void OnBeforeMovement()
    {

    }

    public override void OnEffectApplied()
    {
        _plot.Plant.QueueForRegression = true;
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
