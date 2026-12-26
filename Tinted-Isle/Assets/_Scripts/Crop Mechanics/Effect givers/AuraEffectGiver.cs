using System.Collections.Generic;
using UnityEngine;

public class AuraEffectGiver : EffectGiver
{
    public override void DisableEffectGiver()
    {
        for (int i = 0; i < _affected.Count; i++)
        {
            Plot plot = _affected[i];
            if (IsEffectPresent(plot, out EffectComponent effect))
            {
                effect.RemoveStack();
            }
        }
        _affected.Clear();

        base.DisableEffectGiver();
    }

    private void Update()
    {
        TryToGiveEffect();
    }
}
