using System.Collections.Generic;
using UnityEngine;

public class EffectGiver : MonoBehaviour
{
    public EffectDefinition EffectDef;
    [SerializeField] List<Plot> affectedPlots = new List<Plot>();

    [SerializeField] Plot plot;

    private void Start()
    {
        plot = GetComponentInParent<Plot>();
    }

    private void Update()
    {
        if (EffectDef.Name != null && EffectDef.Name.Length > 0)
        {
            List<Plot> targetPlots = EffectDef.Shape.GetPlotsInShape(plot.Coords);
            for (int i = 0; i < targetPlots.Count; i++)
            {
                Plot target = targetPlots[i];
                bool conditionMet = EffectDef.Condition.CheckCondition(target) && !affectedPlots.Contains(target);
                if (conditionMet)
                {
                    AddEffect(target);
                }
            }
        }
    }

    private void AddEffect(Plot target)
    {
        Effect[] allCurrentlyAttachedEffects = target.GetComponents<Effect>();
        for (int i = 0; i < allCurrentlyAttachedEffects.Length; i++)
        {
            Effect attachedEffect = allCurrentlyAttachedEffects[i];
            if (attachedEffect.IsEqual(EffectDef))
            {
                if (EffectDef.CanStack)
                {
                    attachedEffect.AddStack();
                    affectedPlots.Add(target);
                }
                return;
            }
        }
        target.gameObject.AddComponent<Effect>().Initialize(EffectDef, target);
        affectedPlots.Add(target);
    }
}
