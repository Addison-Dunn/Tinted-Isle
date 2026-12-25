using System.Collections.Generic;
using UnityEngine;

public class AuraEffectGiver : EffectGiver
{
    private List<IEffectReceiver> _affected = new();



    private void Update()
    {
        var targets = EffectDef.Action.AttachEffectTo switch
        {
            EffectTarget.Plant => EffectDef.Shape.GetPlotsInShape<Plant>(transform.position),
            EffectTarget.Plot => EffectDef.Shape.GetPlotsInShape<Plot>(transform.position),
            _ => null
        };
    }

    private List<IEffectReceiver> GetEffectTargets()
    {

        return EffectDef.Action.AttachEffectTo switch
        {
            EffectTarget.Plant => EffectDef.Shape.GetPlotsInShape<Plant>(transform.position),
            EffectTarget.Plot => EffectDef.Shape.GetPlotsInShape<Plot>(transform.position)
        };
        // if using transform.position becomes a problem, I recommend putting the effect givers
        // on their own empty game object. Yes, we could just get a reference to the plot in awake
        // and use its coords, but let's keep this system as decoupled as possible
    }
}
