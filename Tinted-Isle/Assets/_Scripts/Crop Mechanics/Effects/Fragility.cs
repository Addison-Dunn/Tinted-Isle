using UnityEngine;

public class Fragility : Effect
{
    public override EffectType Type => EffectType.MoveLimit;

    public override void OnMovement()
    {
        Debug.Log("OnMovement called");
        _component.AddStack();
        if (_component.StackCount > _action.MoveLimit)
        {
            _plot.Plant.DestroyPlant();
            Destroy();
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
}
