using UnityEngine;

public class EffectIconSingleton : MonoBehaviour
{
    public static EffectIconSingleton Instance;

    public EffectIconSprites Icons => _iconSprites;

    [SerializeField] EffectIconSprites _iconSprites;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(this);
        }
    }
}
