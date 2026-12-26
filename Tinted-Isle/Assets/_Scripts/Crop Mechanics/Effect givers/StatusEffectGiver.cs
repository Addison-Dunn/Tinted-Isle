using UnityEngine;

public class StatusEffectGiver : EffectGiver
{
    public override EffectCategory Category => EffectCategory.Status;

    public override void OnBeforeGrowth()
    {
        if (_effectDef.Activation == ActivationType.BeforeDayStart)
        {
            TryToGiveEffect();
        }
    }

    public override void OnGrowth()
    {
        if (_effectDef.Activation == ActivationType.Growth)
        {
            TryToGiveEffect();
        }
    }

    public override void OnMovement()
    {
        if (_effectDef.Activation == ActivationType.Movement)
        {
            TryToGiveEffect();
        }
    }

    public override void OnPlacement()
    {
        if (_effectDef.Activation == ActivationType.Placement)
        {
            TryToGiveEffect();
        }
    }

    public override void OnUpdate()
    {

    }
}
