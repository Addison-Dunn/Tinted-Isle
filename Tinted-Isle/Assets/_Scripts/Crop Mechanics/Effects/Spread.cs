using UnityEngine;

public class Spread : Effect
{
    public override EffectType Type => EffectType.Spread;

    public override void OnBeforeMovement()
    {

    }

    public override void OnEffectApplied()
    {
        _plot.Plant.GiveNewSOWithoutResettingValues(_originPlot.Plant.PlantSO);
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
