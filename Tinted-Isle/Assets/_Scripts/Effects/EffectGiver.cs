using System.Collections.Generic;
using UnityEngine;

public class EffectGiver : MonoBehaviour
{
    [SerializeField] EffectDefinition effect;
    [SerializeField] List<Plot> affectedPlots;

    private Plot plot;

    private void Start()
    {
        plot = GetComponentInParent<Plot>();
    }

    private void Update()
    {
        List<Plot> targetPlots = effect.Shape.GetPlotsInShape(plot.Coords);
        for (int i = 0; i < targetPlots.Count; i++)
        {
            Plot target = targetPlots[i];

            bool conditionMet = effect.Condition.CheckCondition(target) && !affectedPlots.Contains(target);
            if (conditionMet)
            {
                AddEffect(target);
            }
        }
    }

    private void AddEffect(Plot target)
    {
        Effect[] allCurrentlyAttachedEffects = target.GetComponents<Effect>();
        for (int i = 0; i < allCurrentlyAttachedEffects.Length; i++)
        {
            Effect attachedEffect = allCurrentlyAttachedEffects[i];
            if (attachedEffect.IsEqual(effect))
            {
                if (effect.CanStack)
                {
                    attachedEffect.AddStack();
                    affectedPlots.Add(target);
                }
                return;
            }
        }
        target.gameObject.AddComponent<Effect>().Initialize(effect, target);
        affectedPlots.Add(target);
    }
}
