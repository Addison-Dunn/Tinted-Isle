using System.Collections.Generic;
using UnityEngine;

public class EffectGiver : MonoBehaviour
{
    public EffectDefinition EffectDef;
    [SerializeField] List<Plot> affectedPlots = new List<Plot>();

    [SerializeField] Plot plot;

    public void DayStarted()
    {
        if (effect.Activation == ActivationType.DayStart || effect.Activation == ActivationType.PlacementAndDayStart)
        {
            TryToDoEffect();
        }
    }

    public void PlantPlaced(Plot plotParent)
    {
        plot = plotParent;
        if (effect.Activation == ActivationType.Placement || effect.Activation == ActivationType.PlacementAndDayStart)
        {
            TryToDoEffect();
        }
    }

    private void Update()
    {
        if (effect.Activation == ActivationType.Update)
        {
            TryToDoEffect();
        }
    }

    private void TryToDoEffect()
    {
        List<Plot> targetPlots = effect.Shape.GetPlotsInShape(plot.Coords);

        if (effect.RemoveOutOfRange)
        {
            RemoveOutOfRangeAffectedPlots(targetPlots);
        }

        for (int i = 0; i < targetPlots.Count; i++)
        {
            Plot target = targetPlots[i];

            bool conditionMet = effect.Condition.CheckCondition(target);
            if (conditionMet && (!affectedPlots.Contains(target) || effect.CanApplyToPreviouslyAffected))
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

    private void RemoveOutOfRangeAffectedPlots(List<Plot> plotsInRange)
    {
        for (int a = 0; a < affectedPlots.Count; a++)
        {
            Plot affectedPlot = affectedPlots[a];
            bool isWithinRange = false;
            for (int i = 0; i < plotsInRange.Count; i++)
            {
                if (plotsInRange[i] == affectedPlot)
                {
                    isWithinRange = true;
                    break;
                }
            }
            if (!isWithinRange && CheckIfEffectIsPresent(affectedPlot, out Effect effectAlreadyAttached))
            {
                effectAlreadyAttached.RemoveStack();
            }
        }
    }

    private void AddEffect(Plot target)
    {
        if (CheckIfEffectIsPresent(target, out Effect effectAlreadyAttached))
        {
            if (effect.CanStack)
            {
                effectAlreadyAttached.AddStack();
                affectedPlots.Add(target);
            }
            return;
        }

        target.gameObject.AddComponent<Effect>().Initialize(effect, target, plot);
        affectedPlots.Add(target);
    }

    private bool CheckIfEffectIsPresent(Plot target, out Effect effectAlreadyAttached)
    {
        Effect[] allCurrentlyAttachedEffects = target.GetComponents<Effect>();
        for (int i = 0; i < allCurrentlyAttachedEffects.Length; i++)
        {
            Effect attachedEffect = allCurrentlyAttachedEffects[i];
            if (attachedEffect.IsEqual(EffectDef))
            {
                effectAlreadyAttached = attachedEffect;
                return true;
            }
        }
        effectAlreadyAttached = null;
        return false;
    }
}
