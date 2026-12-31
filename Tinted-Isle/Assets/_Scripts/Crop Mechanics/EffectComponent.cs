using UnityEngine;

public class EffectComponent : MonoBehaviour
{
    public Effect Effect;
    public int StackCount => _stackCount;
    public bool FollowPlant => _effectDef.FollowPlantWhenMoved;
    public string Name => _effectDef.Action.ID;

    private Plot _plot;
    private EffectGiver _originGiver;
    private EffectDefinition _effectDef;

    private bool _applied;
    [SerializeField][ReadOnly] int _stackCount;

    public EffectComponent Initialize(EffectDefinition definition, Plot plot, EffectGiver originGiver)
    {
        _effectDef = definition;
        Effect = EffectFactory.GetEffect(_effectDef.Action.Type);
        _originGiver = originGiver;

        _stackCount = 1;
        SubscribeToCallbacks();
        Effect.Initialize(_plot, _originGiver.Plot, _originGiver, _effectDef.Action, this);

        Effect.OnEffectApplied();

        return this;
    }

    public void CopyTo(EffectComponent copy)
    {
        _effectDef = copy._effectDef;
        Effect = copy.Effect;
        _originGiver = copy._originGiver;
        _applied = copy._applied;
        _stackCount = copy._stackCount;

        SubscribeToCallbacks();
        Effect.Initialize(_plot, _originGiver.Plot, _originGiver, _effectDef.Action, this);
    }

    public void AddStack(int addStackCount = 1)
    {
        if (_effectDef.CanStack)
        {
            for (int i = 0; i < addStackCount; i++)
            {
                _stackCount++;
                Effect.OnStackAdded();
            }
        }
    }

    public void RemoveStack()
    {
        _stackCount--;
        if (_stackCount == 0)
        {
            RemoveEffect();
            return;
        }
        Effect.OnStackRemoved();
    }

    public void RemoveEffect()
    {
        Effect.OnRemoval();
        UnsubscribeFromCallbacks();
        Destroy(this);
    }

    public void DestroyGameObject(GameObject gameObjectToDestroy)
    {
        Destroy(gameObjectToDestroy);
    }

    public GameManager GetGameManager() => FindAnyObjectByType<GameManager>();

    private void Awake()
    {
        _plot = GetComponentInParent<Plot>();
    }

    private void SubscribeToCallbacks()
    {
        _plot.Plant.OnMovement += Effect.OnMovement;
        _plot.Plant.OnBeforeMovement += Effect.OnBeforeMovement;
        _plot.Plant.OnTryToGrow += Effect.OnGrowth;
        _plot.Plant.OnHarvest += Effect.OnHarvest;
    }
    private void UnsubscribeFromCallbacks()
    {
        _plot.Plant.OnMovement -= Effect.OnMovement;
        _plot.Plant.OnBeforeMovement -= Effect.OnBeforeMovement;
        _plot.Plant.OnTryToGrow -= Effect.OnGrowth;
        _plot.Plant.OnHarvest -= Effect.OnHarvest;
    }
}
