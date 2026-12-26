using UnityEngine;

public class EffectComponent : MonoBehaviour
{
    public Effect Effect;
    public int StackCount => _stackCount;
    public bool FollowPlant => _followPlant;

    private Plot _plot;
    private EffectGiver _originGiver;
    private EffectDefinition _effectDef;

    private bool _applied;
    private bool _followPlant;
    [SerializeField][ReadOnly] int _stackCount;

    public EffectComponent Initialize(EffectDefinition definition, Plot plot, EffectGiver originGiver)
    {
        _effectDef = definition;
        Effect = EffectFactory.GetEffect(_effectDef.Action.Type);
        _followPlant = _effectDef.FollowPlantWhenMoved;
        _plot = plot;
        _originGiver = originGiver;

        _stackCount = 1;
        SubscribeToCallbacks();
        Effect.Initialize(_plot, _originGiver.Plot, _effectDef.Action, this);

        Effect.OnEffectApplied();

        return this;
    }

    public void CopyTo(EffectComponent copy)
    {
        _effectDef = copy._effectDef;
        Effect = copy.Effect;
        _followPlant = copy.FollowPlant;
        _plot = copy._plot;
        _originGiver = copy._originGiver;
        _applied = copy._applied;
        _stackCount = copy._stackCount;

        SubscribeToCallbacks();
        Effect.Initialize(_plot, _originGiver.Plot, _effectDef.Action, this);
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

    private void SubscribeToCallbacks()
    {
        _plot.Plant.OnMovement += Effect.OnMovement;
        _plot.Plant.OnGrowth += Effect.OnGrowth;
    }
    private void UnsubscribeFromCallbacks()
    {
        _plot.Plant.OnMovement -= Effect.OnMovement;
        _plot.Plant.OnGrowth -= Effect.OnGrowth;
    }
}
