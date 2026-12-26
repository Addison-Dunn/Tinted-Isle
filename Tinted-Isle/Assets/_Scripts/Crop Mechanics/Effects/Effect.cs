using System;
using UnityEngine;

public enum ActionType
{
    Growth,
    Moisture,
    Value,
    Spread,
    Stage,
    MoveLimit,
    Geode,
    Overgrowth,
}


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
            ActionType.Value => new ValueChange(),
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

    public bool IsEqual(Effect effect)
    {
        return effect._action.ID == _action.ID && _action.ID != "";
    }

    public abstract void OnMovement();

    public abstract void OnGrowth();

    public abstract void OnEffectApplied();

    public abstract void OnStackAdded();

    public abstract void OnStackRemoved();

    public abstract void OnRemoval();

    public abstract void OnHarvest();

    private protected void Destroy() => _component.RemoveEffect();

    private protected bool TryGetPlant(out Plant plant)
    {
        plant = _plot.Plant;
        return _plot.HasPlant;
    }
}