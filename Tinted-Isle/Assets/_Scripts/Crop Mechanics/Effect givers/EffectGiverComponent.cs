using UnityEngine;

public class EffectGiverComponent : MonoBehaviour
{
    private EffectGiver _effectGiver;

    private Plot _plot;

    private bool _enabled;

    public EffectGiverComponent Initialize(EffectDefinition effectDefinition, Plot plot)
    {
        _plot = plot;
        _enabled = true;

        _effectGiver = EffectGiverFactory.GetEffectGiver(effectDefinition.Category);
        _effectGiver.Initialize(effectDefinition, _plot);

        SubscribeToEvents();

        return this;
    }

    public void SetActive(bool setActive)
    {
        if (setActive && _enabled || !setActive && !_enabled)
        {
            Debug.Log("tried to enable when enabled or disable when disabled");
            return;
        }

        if (setActive)
        {
            Enable();
            return;
        }
        Disable();
    }

    private void Update()
    {
        if (_enabled)
        {
            _effectGiver.OnUpdate();
        }
        else
        {
            Debug.Log("Effect giver component is disabled on " + _plot.name);
        }
    }

    private void OnDestroy()
    {
        _effectGiver.OnDestroy();
        UnsubscribeFromEvents();
    }

    private void Enable()
    {
        SubscribeToEvents();
        _enabled = true;
    }

    private void Disable()
    {
        UnsubscribeFromEvents();
        _enabled = false;
    }

    private void SubscribeToEvents()
    {
        _plot.Plant.OnPlacement += _effectGiver.OnPlacement;
        _plot.Plant.OnTryToGrow += _effectGiver.OnGrowth;
        _plot.Plant.OnBeforeTryToGrow += _effectGiver.OnBeforeGrowth;
        _plot.Plant.OnMovement += _effectGiver.OnMovement;
    }

    private void UnsubscribeFromEvents()
    {
        _plot.Plant.OnPlacement -= _effectGiver.OnPlacement;
        _plot.Plant.OnTryToGrow -= _effectGiver.OnGrowth;
        _plot.Plant.OnBeforeTryToGrow += _effectGiver.OnBeforeGrowth;
        _plot.Plant.OnMovement -= _effectGiver.OnMovement;
    }
}
