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
public class EffectAction
{
    public ActionType Type;

    public float GrowthChange;
    public int MoistureChange;
    public int ValueChange;
    public int StageChange;
    public int MoveLimit;
    public int GeodeLifespan;
    public int OvergrowthLifespan;

    public void OnAttach(Plot plot)
    {
        switch (Type)
        {
            case ActionType.Growth:
                Growth(plot, GrowthChange);
                break;
            case ActionType.Moisture:
                Moisture(plot, MoistureChange);
                break;
            case ActionType.Value:
                break;
            case ActionType.MoveLimit:
                break;
            case ActionType.Geode:
                break;
            default:
                break;
        }
    }

    public void OnDayProgress(Plot plot)
    {
        switch (Type)
        {
            case ActionType.Spread:
                break;
            case ActionType.Stage:
                break;
            case ActionType.Geode:
                break;
            case ActionType.Overgrowth:
                break;
            default:
                break;
        }
    }

    public void OnDetach(Plot plot)
    {
        switch (Type)
        {
            case ActionType.Growth:
                Growth(plot, -GrowthChange);
                break;
            case ActionType.Value:
                break;
            case ActionType.MoveLimit:
                break;
            default:
                break;
        }
    }

    private void Growth(Plot plot, float growthChange)
    {
        if (TryGetPlant(plot, out Plant plant))
        {
            plant.AddFlatGrowth(growthChange);
        }
    }

    private void Moisture(Plot plot, int moistureChange)
    {
        plot.ChangeMoisture(moistureChange);
    }

    private bool TryGetPlant(Plot plot, out Plant plant)
    {
        plant = plot.Plant;
        return plant != null;
    }
}