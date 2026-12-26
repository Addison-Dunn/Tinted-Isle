using System;
using System.Collections.Generic;
using UnityEngine;

public class EffectGiver : MonoBehaviour
{
    public EffectDefinition EffectDef;
    public Plot Plot => _plot;

    private protected Plot _plot;

    private protected List<Plot> _affected = new();

    public void ClearEffectsOnPlot(Plot plot)
    {
        if (!IsEffectPresent(plot, out EffectComponent effectAlreadyAttached))
        {
            return;
        } 

        for (int i = 0; i < _affected.Count; i++)
        {
            Plot affected = _affected[i];
            if (affected == plot)
            {
                effectAlreadyAttached.RemoveStack();
            }
        }

    }

    public virtual void DisableEffectGiver()
    {
        EffectDef = EffectDefinition.Empty;
    }

    private protected virtual void Awake()
    {
        _plot = GetComponentInParent<Plot>();
    }

    private protected virtual void TryToGiveEffect()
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

            if (!conditionMet && IsPlotInAffectedList(plot, out _))
            {
                RemoveEffect(plot);
            }
        }
    }

    private protected bool IsEffectPresent(Plot plot, out EffectComponent effectAlreadyAttached)
    {
        EffectComponent[] allCurrentlyAttachedEffects = plot.GetEffectsComponents();
        for (int i = 0; i < allCurrentlyAttachedEffects.Length; i++)
        {
            EffectComponent attachedEffect = allCurrentlyAttachedEffects[i];
            if (attachedEffect.Effect.IsEqual(EffectDef.Action.ID))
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

    private void AddEffect(Plot plot)
    {
        if (IsEffectPresent(plot, out EffectComponent effectAlreadyAttached))
        {
            if (EffectDef.CanStack)
            {
                effectAlreadyAttached.AddStack();
                _affected.Add(plot);
            }
            return;
        }

        plot.AddEffect(EffectDef.Action, this);
        _affected.Add(plot);
    }

    private void RemoveEffect(Plot plot)
    {
        for (int i = 0; i < _affected.Count; i++)
        {
            if (plot == _affected[i])
            {
                if (IsEffectPresent(plot, out EffectComponent effectAlreadyAttached))
                {
                    effectAlreadyAttached.RemoveStack();
                }
                _affected.RemoveAt(i);
                i--;
            }
        }
    }
}
