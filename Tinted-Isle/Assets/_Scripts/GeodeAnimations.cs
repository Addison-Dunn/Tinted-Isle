using UnityEngine;

public class GeodeAnimations : MonoBehaviour
{
    Plant _plant;
    AnimationCollection _animations;

    public void OnEnable()
    {
        _plant = GetComponentInParent<Plot>().Plant;
        _animations = GetComponent<AnimationCollection>();
        _plant.OnTryToGrow += _animations.ShakeEffect;
        _plant.OnPlacement += _animations.GrowEffect;

        _plant.OnRegression += _animations.RegressEffect;

        _plant.OnPlacement += _animations.ShakeEffect;
        _plant.OnMovement += _animations.ShakeEffect;
    }

    private void Start()
    {
        _animations.GrowEffect();
    }

    public void OnDisable()
    {
        _plant.OnTryToGrow -= _animations.ShakeEffect;
        _plant.OnPlacement -= _animations.GrowEffect;

        _plant.OnRegression -= _animations.RegressEffect;

        _plant.OnPlacement -= _animations.ShakeEffect;
        _plant.OnMovement -= _animations.ShakeEffect;
    }
}
