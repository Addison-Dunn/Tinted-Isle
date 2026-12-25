using System.Collections.Generic;
using UnityEngine;

public class AuraEffectGiver : EffectGiver
{
    public override void DisableEffectGiver()
    {
        base.DisableEffectGiver();
        for (int i = 0; i < _affected.Count; i++)
        {
            Plot plot = _affected[i];
            if (IsEffectPresent(plot, out Effect effect))
            {
                effect.RemoveStack();
            }
        }
        _affected.Clear();
    }

    private void Update()
    {
        List<Plot> targetPlots = EffectDef.Shape.GetPlotsInShape(_plot.Coords);

        for (int i = 0; i < targetPlots.Count; i++)
        {
            Plot plot = targetPlots[i];

            bool conditionMet = EffectDef.Condition.CheckCondition(plot);
            if (conditionMet && (!IsPlotInAffectedList(plot, out _) || EffectDef.CanApplyToPreviouslyAffected))
            {
                AddEffect(plot);
            }

            if (!conditionMet && IsPlotInAffectedList(plot, out int index))
            {
                RemoveEffect(index);
            }
        }
    }

    private void AddEffect(Plot plot)
    {
        if (IsEffectPresent(plot, out Effect effectAlreadyAttached))
        {
            if (EffectDef.CanStack)
            {
                effectAlreadyAttached.AddStack();
                _affected.Add(plot);
            }
            return;
        }

        plot.AddEffect(EffectDef, this);
        _affected.Add(plot);
    }

    private void RemoveEffect(int index)
    {
        Plot plot = _affected[index];
        if (IsEffectPresent(plot, out Effect effectAlreadyAttached))
        {
            effectAlreadyAttached.RemoveStack();
        }
        _affected.RemoveAt(index);
    }

    private bool IsEffectPresent(Plot plot, out Effect effectAlreadyAttached)
    {
        Effect[] allCurrentlyAttachedEffects = plot.GetEffects();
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

    private bool IsPlotInAffectedList(Plot plotToSearchFor, out int index)
    {
        for (index = 0; index < _affected.Count; index++)
        {
            if (_affected[index] == plotToSearchFor)
            {
                return true;
            }
        }
        return false;
    }
}
