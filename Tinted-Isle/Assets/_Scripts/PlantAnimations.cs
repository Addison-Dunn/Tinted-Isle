using System.Collections;
using UnityEngine;

public class PlantAnimations : MonoBehaviour
{
    Plant _plant;
    AnimationCollection _animations;

    public void Initialize()
    {
        _plant = GetComponentInParent<Plant>();
        _animations = GetComponent<AnimationCollection>();
        _plant.OnTryToGrow += _animations.GrowEffect;
        _plant.OnPlacement += _animations.GrowEffect;

        _plant.OnRegression += _animations.RegressEffect;

        _plant.OnPlacement += _animations.ShakeEffect;
        _plant.OnMovement += _animations.ShakeEffect;
    }

    public void Disable()
    {
        _plant.OnTryToGrow -= _animations.GrowEffect;
        _plant.OnPlacement -= _animations.GrowEffect;

        _plant.OnRegression -= _animations.RegressEffect;

        _plant.OnPlacement -= _animations.ShakeEffect;
        _plant.OnMovement -= _animations.ShakeEffect;
    }
}
