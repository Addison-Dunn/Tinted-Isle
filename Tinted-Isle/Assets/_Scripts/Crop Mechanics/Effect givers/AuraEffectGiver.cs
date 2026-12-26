using System.Collections.Generic;
using UnityEngine;

public class AuraEffectGiver : EffectGiver
{
    public override EffectCategory Category => EffectCategory.Aura;

    public override void OnUpdate()
    {
        TryToGiveEffect();
    }

    public override void OnGrowth()
    {

    }

    public override void OnMovement()
    {

    }

    public override void OnPlacement()
    {

    }

    public override void OnBeforeGrowth()
    {

    }
}
