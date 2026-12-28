using UnityEngine;

public class Overgrowth : Effect
{
    public override EffectType Type => EffectType.Overgrowth;

    private int _overGrowthStacks;

    public override void OnEffectApplied()
    {
        _overGrowthStacks = _action.OvergrowthLifespan;
        _plot.Plant.SetEffectGiversActive(false);
    }

    public override void OnGrowth()
    {
        _overGrowthStacks--;
        if (_overGrowthStacks == 0)
        {
            DestroySelf();
        }
    }

    public override void OnRemoval()
    {
        _plot.Plant.SetEffectGiversActive(true);
        _originGver.RemovePlotFromAffectedList(_plot);
    }

    public override void OnHarvest()
    {

    }

    public override void OnMovement()
    {

    }

    public override void OnStackAdded()
    {

    }

    public override void OnStackRemoved()
    {

    }

    public override void OnBeforeMovement()
    {

    }
}
