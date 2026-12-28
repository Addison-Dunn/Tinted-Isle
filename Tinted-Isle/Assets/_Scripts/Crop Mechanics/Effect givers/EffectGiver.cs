using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class EffectGiver
{
    public EffectDefinition EffectDef => _effectDef;
    public Plot Plot => _plot;
    public virtual EffectCategory Category => EffectCategory.Aura;

    private protected EffectDefinition _effectDef;
    private protected Plot _plot;
    private protected List<Plot> _affected = new();

    public EffectGiver Initialize(EffectDefinition effectDefinition, Plot plot)
    {
        _effectDef = effectDefinition;
        _plot = plot;
        return this;
    }

    public abstract void OnPlacement();

    public abstract void OnUpdate();

    public abstract void OnGrowth();

    public abstract void OnBeforeGrowth();

    public abstract void OnMovement();

    public void RemovePlotFromAffectedList(Plot plot)
    {
        _affected.Remove(plot);
    }

    public void OnDestroy()
    {
        for (int i = 0; i < _affected.Count; i++)
        {
            Plot plot = _affected[i];
            if (IsEffectPresent(plot, out EffectComponent effectAlreadyAttached))
            {
                effectAlreadyAttached.RemoveStack();
            }
        }
    }

    private protected void TryToGiveEffect()
    {
        List<Plot> targetPlots = _effectDef.Shape.GetPlotsInShape(_plot.Coords);

        for (int i = 0; i < targetPlots.Count; i++)
        {
            Plot plot = targetPlots[i];

            bool conditionMet = _effectDef.Condition.CheckCondition(plot);
            if (conditionMet && (!IsPlotInAffectedList(plot) || _effectDef.CanApplyToPreviouslyAffected))
            {
                AddEffect(plot);
            }

            if (!conditionMet && IsPlotInAffectedList(plot))
            {
                RemoveEffect(plot);
            }
        }
    }

    private bool IsPlotInAffectedList(Plot plot)
    {
        for (int i = 0; i < _affected.Count; i++)
        {
            if (_affected[i].gameObject.name == plot.gameObject.name)
            {
                return true;
            }
        }
        return false;
    }

    private protected bool IsEffectPresent(Plot plot, out EffectComponent effectAlreadyAttached)
    {
        List<EffectComponent> allCurrentlyAttachedEffects = new();
        allCurrentlyAttachedEffects.AddRange(plot.Effects.GetEffectComponents());
        allCurrentlyAttachedEffects.AddRange(plot.Statuses.GetEffectComponents());

        for (int i = 0; i < allCurrentlyAttachedEffects.Count; i++)
        {
            EffectComponent attachedEffect = allCurrentlyAttachedEffects[i];
            if (attachedEffect.Effect.IsEqual(_effectDef.Action.ID))
            {
                effectAlreadyAttached = attachedEffect;
                return true;
            }
        }
        effectAlreadyAttached = null;
        return false;
    }

    private void AddEffect(Plot plot)
    {
        if (IsEffectPresent(plot, out EffectComponent effectAlreadyAttached))
        {
            if (_effectDef.CanStack)
            {
                effectAlreadyAttached.AddStack();
                _affected.Add(plot);
            }
            return;
        }

        if (_effectDef.Category == EffectCategory.Status)
        {
            plot.Statuses.AddEffect(_effectDef, this);
        }
        else
        {
            plot.Effects.AddEffect(_effectDef, this);
        }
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
