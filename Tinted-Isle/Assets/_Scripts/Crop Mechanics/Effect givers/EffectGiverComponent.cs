using UnityEngine;

public class EffectGiverComponent : MonoBehaviour
{
    private EffectGiver _effectGiver;

    private Plot _plot;

    public EffectGiverComponent Initialize(EffectDefinition effectDefinition, Plot plot)
    {
        _plot = plot;

        _effectGiver = EffectGiverFactory.GetEffectGiver(effectDefinition.Category);
        _effectGiver.Initialize(effectDefinition, _plot);
        
        _plot.Plant.OnPlacement += _effectGiver.OnPlacement;
        _plot.Plant.OnTryToGrow += _effectGiver.OnGrowth;
        _plot.Plant.OnBeforeTryToGrow += _effectGiver.OnBeforeGrowth;
        _plot.Plant.OnMovement += _effectGiver.OnMovement;

        return this;
    }

    private void Update()
    {
        _effectGiver.OnUpdate();
    }

    private void OnDestroy()
    {
        _effectGiver.OnDestroy();
        _plot.Plant.OnPlacement -= _effectGiver.OnPlacement;
        _plot.Plant.OnTryToGrow -= _effectGiver.OnGrowth;
        _plot.Plant.OnBeforeTryToGrow += _effectGiver.OnBeforeGrowth;
        _plot.Plant.OnMovement -= _effectGiver.OnMovement;
    }
}
