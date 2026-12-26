using System;
using UnityEngine;


[Serializable]
public abstract class Effect
{
    private protected EffectAction _action;
    private protected Plot _plot;
    private protected EffectComponent _component;

    public static Effect EnumToEffect(ActionType effectType)
    {
        return effectType switch
        {
            ActionType.Growth => new GrowthChange(),
            ActionType.Moisture => new MoistureChange(),
            _ => null
        };
    }

    public void Initialize(Plot plot, EffectAction action, EffectComponent component)
    {
        _plot = plot;
        _action = action;
        _component = component;
    }

    public bool IsEqual(string ID)
    {
        return ID == _action.ID && ID != "";
    }

    public abstract void OnMovement();

    public abstract void OnGrowth();

    public abstract void OnEffectApplied();

    public abstract void OnStackAdded();

    public abstract void OnStackRemoved();

    public abstract void OnRemoval();

    private protected bool TryGetPlant(out Plant plant)
    {
        plant = _plot.Plant;
        return _plot.HasPlant;
    }
}