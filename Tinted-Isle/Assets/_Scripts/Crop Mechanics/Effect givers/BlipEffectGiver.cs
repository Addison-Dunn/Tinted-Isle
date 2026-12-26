using UnityEngine;

public class BlipEffectGiver : EffectGiver
{
    #region Subscribing and unsubscribing
    private void OnEnable()
    {
        switch (EffectDef.Activation)
        {
            case ActivationType.Placement:
                _plot.Plant.OnPlacement += TryToGiveEffect;
                break;
            case ActivationType.Growth:
                _plot.Plant.OnGrowth += TryToGiveEffect;
                break;
            case ActivationType.Movement:
                _plot.Plant.OnMovement += TryToGiveEffect;
                break;
            default:
                break;
        }
    }

    private void OnDisable()
    {
        switch (EffectDef.Activation)
        {
            case ActivationType.Placement:
                _plot.Plant.OnPlacement -= TryToGiveEffect;
                break;
            case ActivationType.Growth:
                _plot.Plant.OnGrowth -= TryToGiveEffect;
                break;
            case ActivationType.Movement:
                _plot.Plant.OnMovement -= TryToGiveEffect;
                break;
            default:
                break;
        }
    }
    #endregion
}
