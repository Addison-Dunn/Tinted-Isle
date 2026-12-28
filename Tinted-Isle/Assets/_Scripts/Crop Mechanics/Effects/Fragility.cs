using UnityEngine;

public class Fragility : Effect
{
    public override EffectType Type => EffectType.MoveLimit;

    public override void OnMovement()
    {
        _component.AddStack();
        if (_component.StackCount > _action.MoveLimit)
        {
            _plot.Plant.DestroyPlant();
            DestroySelf();
        }
    }

    public override void OnEffectApplied()
    {

    }

    public override void OnGrowth()
    {

    }

    public override void OnHarvest()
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
