using System;
using UnityEngine;

public enum EffectType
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
    public virtual EffectType Type => EffectType.Growth;

    public Sprite Icon;

    private protected EffectAction _action;
    private protected Plot _plot;
    private protected Plot _originPlot;
    private protected EffectGiver _originGver;
    private protected EffectComponent _component;
    private protected GameManager _gameManager;

    public void Initialize(Plot plot, Plot originPlot, EffectGiver originGiver, EffectAction action, EffectComponent component)
    {
        _plot = plot;
        _originPlot = originPlot;
        _originGver = originGiver;
        _action = action;
        _component = component;

        _gameManager = _component.GetGameManager();
    }

    public bool IsEqual(string ID)
    {
        return ID == _action.ID && ID != "";
    }

    public bool IsEqual(Effect effect)
    {
        return effect._action.ID == _action.ID && _action.ID != "";
    }

    public abstract void OnBeforeMovement();

    public abstract void OnMovement();

    public abstract void OnGrowth();

    public abstract void OnEffectApplied();

    public abstract void OnStackAdded();

    public abstract void OnStackRemoved();

    public abstract void OnRemoval();

    public abstract void OnHarvest();

    private protected void DestroySelf() => _component.RemoveEffect();

    private protected void DestroyGameObject(GameObject gameObjectToDestroy) => _component.DestroyGameObject(gameObjectToDestroy);

    private protected bool TryGetPlant(out Plant plant)
    {
        plant = _plot.Plant;
        return _plot.HasPlant;
    }
}