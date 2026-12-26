using UnityEngine;

public class EffectComponent : MonoBehaviour
{
    public Effect Effect;

    private protected Plot _plot;
    private protected EffectGiver _originGiver;

    private protected bool _applied;
    [SerializeField][ReadOnly] string _iD;
    [SerializeField][ReadOnly] protected int _stackCount;

    public EffectComponent Initialize(EffectAction action, Plot plot, EffectGiver originGiver)
    {
        _iD = action.ID;

        Effect = Effect.EnumToEffect(action.Type);
        _plot = plot;
        _originGiver = originGiver;

        _stackCount = 1;
        SubscribeToCallbacks();
        Effect.Initialize(_plot, action, this);

        Effect.OnEffectApplied();

        return this;
    }

    public void CopyTo(EffectComponent copy)
    {
        Effect = copy.Effect;
        _plot = copy._plot;
        _originGiver = copy._originGiver;
        _applied = copy._applied;
        _stackCount = copy._stackCount;
    }

    public void AddStack()
    {
        _stackCount++;
        Effect.OnStackAdded();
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
