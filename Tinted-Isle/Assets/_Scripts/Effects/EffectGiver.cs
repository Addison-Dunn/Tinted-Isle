using System.Collections.Generic;
using UnityEngine;

public class EffectGiver : MonoBehaviour
{
    public EffectDefinition EffectDef;
    [SerializeField] List<Plot> affectedPlots = new();

    [SerializeField] Plot plot;

    public void DisableEffectGiver()
    {
        EffectDef = EffectDefinition.Empty;
        affectedPlots.Clear();
    }

    public void DayStarted()
    {
        if (EffectDef.Activation == ActivationType.DayStart || EffectDef.Activation == ActivationType.PlacementAndDayStart)
        {
            TryToDoEffect();
        }
    }

    public void PlantPlaced(Plot plotParent)
    {
        plot = plotParent;
        if (EffectDef.Activation == ActivationType.Placement || EffectDef.Activation == ActivationType.PlacementAndDayStart)
        {
            TryToDoEffect();
        }
    }

    public void PlantMoved(Plot plotParent)
    {
        plot = plotParent;
        
        if (EffectDef.Activation == ActivationType.Movement)
        {
            TryToDoEffect();
        }
    }

    private void Update()
    {
        if (EffectDef.Activation == ActivationType.Update)
        {
            TryToDoEffect();
        }
    }

    private void TryToDoEffect()
    {
        if (plot == null)
        {
            plot = GetComponentInParent<Plot>();
        }

        List<Plot> targetPlots = EffectDef.Shape.GetPlotsInShape(plot.Coords);
        if (EffectDef.Name == "Spread")
        {
            Debug.Log("targetPlots.Count: " + targetPlots.Count);
        }

        if (EffectDef.RemoveOutOfRange)
        {
            RemoveOutOfRangeAffectedPlots(targetPlots);
        }

        for (int i = 0; i < targetPlots.Count; i++)
        {
            Plot target = targetPlots[i];

            bool conditionMet = EffectDef.Condition.CheckCondition(target);
            if (EffectDef.Name == "Spread")
            {
                Debug.Log("condition met: " + conditionMet);
            }
            if (conditionMet && (!affectedPlots.Contains(target) || EffectDef.CanApplyToPreviouslyAffected))
            {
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
            if (EffectDef.CanStack)
            {
                effectAlreadyAttached.AddStack();
                affectedPlots.Add(target);
            }
            return;
        }

        target.gameObject.AddComponent<Effect>().Initialize(EffectDef, target, plot);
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
