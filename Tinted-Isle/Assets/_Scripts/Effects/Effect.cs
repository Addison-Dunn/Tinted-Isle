using UnityEngine;

public enum EffectType
{
    RedPositve,
    RedNegative
}
public class Effect : MonoBehaviour
{
    [SerializeField][ReadOnly] string effectName;

    private EffectDefinition effectDefinition;
    private EffectAction action;
    private Plot _plot;
    private Plot _originPlot;

    private bool applied;
    [SerializeField][ReadOnly] int stackCount;

    public Effect Initialize(EffectDefinition definition, Plot plot, Plot originPlot)
    {
        action = definition.Action;
        effectName = definition.Name;
        _plot = plot;
        effectDefinition = definition;
        _originPlot = originPlot;

        stackCount = 1;
        return this;
    }

    public void AddStack()
    {
        stackCount++;
    }

    public void RemoveStack(int removeCount = 1)
    {
        stackCount =- removeCount;
        if (stackCount <= 0)
        {
            Destroy(this);
        }
    }

    public bool IsEqual(EffectDefinition definition)
    {
        return definition.Name == effectDefinition.Name;
    }

    private void Update()
    {
        switch (action.Type)
        {
            case ActionType.Growth:
                if (!applied)
                {
                    Growth(_plot, action.GrowthChange);
                }
                break;
            case ActionType.Moisture:
                if (!applied)
                {
                    Moisture(_plot, action.MoistureChange);
                }
                break;
            case ActionType.Value:
                if (!applied)
                {

                }
                break;
            case ActionType.Spread:
                Spread(_plot);
                break;
            case ActionType.Stage:
                break;
            case ActionType.MoveLimit:
                break;
            case ActionType.Geode:
                break;
            case ActionType.Overgrowth:
                break;
            default:
                break;
        }
    }

    private void OnDisable()
    {
        switch (action.Type)
        {
            case ActionType.Growth:
                if (applied)
                {
                    Growth(_plot, -action.GrowthChange);
                }
                break;
            case ActionType.Value:
                break;
            case ActionType.Stage:
                break;
            case ActionType.MoveLimit:
                break;
            case ActionType.Geode:
                break;
            case ActionType.Overgrowth:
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
            applied = !applied;
        }
    }

    private void Moisture(Plot plot, int moistureChange)
    {
        plot.ChangeMoisture(moistureChange);
        applied = !applied;

        Destroy(this);
    }

    private void Value(Plot plot, int valueChange)
    {

    }

    private void Spread(Plot plot)
    {
        if (TryGetPlant(plot, out Plant plant))
        {
            plant.GiveNewSOWithoutResettingValues(_originPlot.Plant.PlantSO);
            Destroy(this);
        }
    }

    private bool TryGetPlant(Plot plot, out Plant plant)
    {
        plant = plot.Plant;
        return plot.HasPlant;
    }
}