using System;
using UnityEngine;

[Serializable]
public class GrowthChange : Effect
{
    public override EffectType Type => EffectType.Growth;

    public override void OnEffectApplied()
    {
        ChangeGrowth(_action.GrowthChange);

        Icon = _action.GrowthChange switch
        {
            < 0 => EffectIconSingleton.Instance.Icons.NegativeGrowth,
            >= 0 => EffectIconSingleton.Instance.Icons.PositiveGrowth,
            _ => throw new NotImplementedException()
        };
    }

    public override void OnStackAdded()
    {
        ChangeGrowth(_action.GrowthChange);
    }

    public override void OnStackRemoved()
    {
        ChangeGrowth(-_action.GrowthChange);
    }

    public override void OnRemoval()
    {
        ChangeGrowth(-_action.GrowthChange);
    }

    private void ChangeGrowth(float growthChange)
    {
        if (TryGetPlant(out Plant plant))
        {
            plant.StatsComponent.ChangeFlatGrowth(growthChange);
        }
    }

    public override void OnGrowth()
    {

    }

    public override void OnMovement()
    {

    }

    public override void OnHarvest()
    {

    }

    public override void OnBeforeMovement()
    {

    }
}
