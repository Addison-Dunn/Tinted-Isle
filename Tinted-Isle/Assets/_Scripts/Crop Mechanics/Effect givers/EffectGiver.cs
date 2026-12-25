using System;
using System.Collections.Generic;
using UnityEngine;

public class EffectGiver : MonoBehaviour
{
    public EffectDefinition EffectDef;
    public Plot Plot => _plot;

    private protected Plot _plot;

    private protected List<Plot> _affected = new();

    public void EffectTargetWasRemoved(Plot effectTarget)
    {
        _affected.Remove(effectTarget);
    }

    private void Start()
    {
        _plot = GetComponentInParent<Plot>();
    }

    public virtual void DisableEffectGiver()
    {
        EffectDef = EffectDefinition.Empty;
    }


    /*public EffectDefinition EffectDef;
    [SerializeField] List<AppliedEffectInfo> _activeEffects = new();

    [SerializeField] Plot _plot;

    public void RemoveAllActiveEffects()
    {
        for (int i = 0; i < _activeEffects.Count; i++)
        {
            if (IsEffectPresent(_activeEffects[i].AffectedPlot, out Effect effect))
            {
                effect.RemoveStack(_activeEffects[i].StackCount);
            }
        }
        _activeEffects.Clear();
    }

    public void DisableEffectGiver()
    {
        EffectDef = EffectDefinition.Empty;
        RemoveAllActiveEffects();
        _activeEffects.Clear();
    }

    /*public void BeforeDayStart()
    {
        if (EffectDef.Activation == ActivationType.BeforeDayStart)
        {
            TryToDoEffect();
        }
    }

    public void DayStarted()
    {
        if (EffectDef.Activation == ActivationType.Growth)
        {
            TryToDoEffect();
        }
    }

    public void PlantPlaced(Plot plotParent)
    {
        _plot = plotParent;
        if (EffectDef.Activation == ActivationType.Placement)
        {
            TryToDoEffect();
        }
    }

    public void PlantMoved(Plot plotParent)
    {
        _plot = plotParent;

        if (EffectDef.Activation == ActivationType.Movement)
        {
            TryToDoEffect();
        }
    }*/

    /*public void Initialize(Plot plotParent, Plant plantAttachedTo)
    {
        _plot = plotParent;

        if (EffectDef.Category == EffectCategory.Aura)
        {
            return;
        }
        switch (EffectDef.Activation)
        {
            case ActivationType.Placement:
                plantAttachedTo.OnPlacement += DoEffect;
                break;
            case ActivationType.Growth:
                plantAttachedTo.OnGrowth += DoEffect;
                break;
            case ActivationType.Movement:
                plantAttachedTo.OnMovement += DoEffect;
                break;
            default:
                break;
        }
    }

    private void Update()
    {
        if (EffectDef.Category == EffectCategory.Aura)
        {
            DoAuraEffect();
        }
    }

    private void DoAuraEffect()
    {
        List<Plot> targetPlots = EffectDef.Shape.GetPlotsInShape(_plot.Coords);

        if (EffectDef.RemoveOutOfRange)
        {
            RemoveOutOfRangeAffectedPlots(targetPlots);
        }

        for (int i = 0; i < targetPlots.Count; i++)
        {
            Plot target = targetPlots[i];

            bool conditionMet = EffectDef.Condition.CheckCondition(target);
            if (conditionMet && (!IsPlotInAffectedList(target, out _) || EffectDef.CanApplyToPreviouslyAffected))
            {
                AddEffect(target);
            }

            if (!conditionMet && IsPlotInAffectedList(target, out int index))
            {
                RemoveEffect(index);
            }
        }
    }

    private void DoEffect()
    {
        List<Plot> targetPlots = EffectDef.Shape.GetPlotsInShape(_plot.Coords);

        for (int i = 0; i < targetPlots.Count; i++)
        {
            Plot target = targetPlots[i];

            if (EffectDef.Condition.CheckCondition(target))
            {
                if (EffectDef.Action.TargetCrops)
                {
                    AddEffect(target.Plant);
                }
                else
                {
                    AddEffect(target);
                }
            }
        }
    }

    private void RemoveOutOfRangeAffectedPlots(List<Plot> plotsInRange)
    {
        for (int a = 0; a < _activeEffects.Count; a++)
        {
            AppliedEffectInfo activeEffect = _activeEffects[a];
            Plot affectedPlot = activeEffect.AffectedPlot;

            bool isWithinRange = plotsInRange.Contains(affectedPlot);

            if (!isWithinRange && IsEffectPresent(affectedPlot, out Effect effectAlreadyAttached))
            {
                effectAlreadyAttached.RemoveStack(activeEffect.StackCount);
                _activeEffects.RemoveAt(a);
            }
        }
    }

    private void RemoveEffect(int activeEffectIndex)
    {
        AppliedEffectInfo activeEffect = _activeEffects[activeEffectIndex];
        if (IsEffectPresent(activeEffect.AffectedPlot, out Effect effectAlreadyAttached))
        {
            effectAlreadyAttached.RemoveStack(activeEffect.StackCount);
            _activeEffects.RemoveAt(activeEffectIndex);
        }
    }

    private void AddEffect<T>(T target) where T : Plant, IEffectChecker
    {
        if (IsEffectPresent(target, out Effect effectAlreadyAttached))
        {
            if (EffectDef.CanStack)
            {
                effectAlreadyAttached.AddStack();
            }
            return;
        }

        //target.gameObject.AddComponent<Effect>().Initialize(EffectDef, target., _plot);
    }

    private void AddEffect(Plot target)
    {
        if (IsEffectPresent(target, out Effect effectAlreadyAttached))
        {
            if (EffectDef.CanStack)
            {
                effectAlreadyAttached.AddStack();
                if (IsPlotInAffectedList(target, out int index))
                {
                    ChangeActiveEffectStackCount(index, 1);
                }
                else
                {
                    _activeEffects.Add(new(1, target));
                }
            }
            return;
        }

        target.gameObject.AddComponent<Effect>().Initialize(EffectDef, target, _plot);
        _activeEffects.Add(new(1, target));
    }

    private bool IsEffectPresent<T>(T target, out Effect effectAlreadyAttached) where T : IEffectChecker
    {
        Effect[] allCurrentlyAttachedEffects = target.GetEffects();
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
        for (index = 0; index < _activeEffects.Count; index++)
        {
            AppliedEffectInfo appliedEffect = _activeEffects[index];
            if (appliedEffect.AffectedPlot == plotToSearchFor)
            {
                return true;
            }
        }
        return false;
    }

    private AppliedEffectInfo NewEffectInfo(Plot targetPlot)
    {
        return new(1, targetPlot);
    }

    private void ChangeActiveEffectStackCount(int index, int stackCountToAdd = 0)
    {
        AppliedEffectInfo effectInfo = _activeEffects[index];
        _activeEffects[index] = new(effectInfo.StackCount + stackCountToAdd, effectInfo.AffectedPlot);
    }

    [Serializable]
    private struct AppliedEffectInfo
    {
        public static AppliedEffectInfo Empty;

        public int StackCount;
        public Plot AffectedPlot;

        public AppliedEffectInfo(int stackCount, Plot affectedPlot)
        {
            StackCount = stackCount;
            AffectedPlot = affectedPlot;
        }
    }*/
}
