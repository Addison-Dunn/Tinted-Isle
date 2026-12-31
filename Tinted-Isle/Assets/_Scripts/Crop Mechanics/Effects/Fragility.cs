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
            return;
        }

        Icon = _component.StackCount switch
        {
            2 => EffectIconSingleton.Instance.Icons.Fragility[1],
            3 => EffectIconSingleton.Instance.Icons.Fragility[2],
            _ => throw new System.NotImplementedException(),
        };
    }

    public override void OnEffectApplied()
    {
        Icon = EffectIconSingleton.Instance.Icons.Fragility[0];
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
