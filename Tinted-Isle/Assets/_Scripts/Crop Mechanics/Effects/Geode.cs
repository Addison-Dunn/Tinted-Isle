using UnityEngine;

public class Geode : Effect
{
    public override EffectType Type => EffectType.Geode;

    private GameObject _geode;

    public override void OnEffectApplied()
    {
        _geode = _gameManager.SpawnGeodeOnPlot(_plot);
        _plot.Plant.SetSpriteVisible(false);
    }

    public override void OnGrowth()
    {
        if (_plot.Plant.Stage == 4)
        {
            DestroyGameObject(_geode);
            _plot.Plant.SetSpriteVisible(true);
            DestroySelf();
        }
    }

    public override void OnBeforeMovement()
    {
        Debug.Log("OnBeforeMovement: " + _plot);
        DestroyGameObject(_geode);
        _plot.Plant.SetSpriteVisible(true);
    }

    public override void OnMovement()
    {
        Debug.Log("OnMovement: " + _plot);
        _geode = _gameManager.SpawnGeodeOnPlot(_plot);
        _plot.Plant.SetSpriteVisible(false);
    }

    public override void OnHarvest()
    {

    }

    public override void OnRemoval()
    {

    }

    public override void OnStackAdded()
    {

    }

    public override void OnStackRemoved()
    {

    }
}
