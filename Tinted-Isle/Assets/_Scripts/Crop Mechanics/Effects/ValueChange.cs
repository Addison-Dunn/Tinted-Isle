using UnityEngine;

public class ValueChange : Effect
{
    public override EffectType Type => EffectType.Value;

    public override void OnHarvest()
    {
        _plot.Plant.StatsComponent.ChangeFlatValue(_action.ValueChange * _component.StackCount);
        DestroySelf();
    }

    public override void OnEffectApplied()
    {
        Icon = EffectIconSingleton.Instance.Icons.ValueAdd;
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

    public override void OnBeforeMovement()
    {

    }
}
