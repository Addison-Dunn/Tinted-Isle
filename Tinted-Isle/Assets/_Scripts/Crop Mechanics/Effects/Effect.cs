using UnityEngine;


public class Effect : MonoBehaviour
{
    public EffectDefinition Definition => _definition;

    [SerializeField][ReadOnly] string _effectName;

    private EffectDefinition _definition;
    private EffectAction _action;
    private Plot _plot;
    private EffectGiver _originGiver;

    private bool _applied;
    [SerializeField][ReadOnly] int stackCount;

    public Effect Initialize(EffectDefinition definition, Plot plot, EffectGiver originGiver)
    {
        _action = definition.Action;
        _effectName = definition.Name;
        _plot = plot;
        _definition = definition;
        _originGiver = originGiver;

        stackCount = 1;
        return this;
    }

    public void CopyTo(Effect effectToCopy)
    {
        _definition = effectToCopy._definition;
        _effectName = effectToCopy._effectName;
        _action = effectToCopy._action;
        _plot = effectToCopy._plot;
        _originGiver = effectToCopy._originGiver;
        _applied = effectToCopy._applied;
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

    public void RemoveEffect()
    {
        _originGiver.EffectTargetWasRemoved(_plot);
        Destroy(this);
    }

    public bool IsEqual(EffectDefinition definition)
    {
        return definition.Name == _definition.Name;
    }

    private void Update()
    {
        switch (_action.Type)
        {
            case ActionType.Growth:
                if (!_applied)
                {
                    Growth(_plot, _action.GrowthChange);
                }
                break;
            case ActionType.Moisture:
                if (!_applied)
                {
                    Moisture(_plot, _action.MoistureChange);
                }
                break;
            case ActionType.Value:
                if (!_applied)
                {

                }
                break;
            case ActionType.Spread:
                Spread(_plot);
                break;
            case ActionType.Stage:
                Stage(_plot, _action.StageChange);
                break;
            case ActionType.MoveLimit:
                MoveLimit(_plot, _action.MoveLimit);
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
        switch (_action.Type)
        {
            case ActionType.Growth:
                if (_applied)
                {
                    Growth(_plot, -_action.GrowthChange);
                }
                break;
            case ActionType.Value:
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
            plant.ChangeFlatGrowth(growthChange);
            _applied = !_applied;
        }
    }

    private void Moisture(Plot plot, int moistureChange)
    {
        plot.ChangeMoisture(moistureChange);
        _applied = !_applied;

        Destroy(this);
    }

    private void Value(Plot plot, int valueChange)
    {

    }

    private void Spread(Plot plot)
    {
        if (TryGetPlant(plot, out Plant plant))
        {
            plant.GiveNewSOWithoutResettingValues(_originGiver.Plot.Plant.PlantSO);
            Destroy(this);
        }
    }

    private void Stage(Plot plot, int stageChange) // this is not implemented fully. only enough for blue to exist
    {
        if (TryGetPlant(plot, out Plant plant))
        {
            plant.QueueForRegression = true;
            Destroy(this);
        }
    }

    private void MoveLimit(Plot plot, int maxMoveCount)
    {
        if (TryGetPlant(plot, out Plant plant))
        {
            //plant.CapMaxMoves = true;
            //plant.MaxMoves = maxMoveCount;
            Destroy(this);
        }
    }

    private bool TryGetPlant(Plot plot, out Plant plant)
    {
        plant = plot.Plant;
        return plot.HasPlant;
    }
}