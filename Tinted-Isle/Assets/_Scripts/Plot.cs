using NUnit.Framework;
using UnityEngine;

public enum Moisture
{
    Desert,
    Dry,
    Normal,
    Wet,
    Marsh
}

public class Plot : MonoBehaviour
{
    [SerializeField] SpriteRenderer _spriteRenderer;
    [SerializeField] GameObject _effectsContainer;
    [SerializeField] GameObject _statusesContainer;
    [SerializeField] Sprite _covered;
    [SerializeField] Sprite _desert;
    [SerializeField] Sprite _dry;
    [SerializeField] Sprite _normal;
    [SerializeField] Sprite _wet;
    [SerializeField] Sprite _marsh;

    public Moisture Moisture => _moisture;
    public bool Purchased;
    public Vector2Int Coords => new((int)transform.position.x, (int)transform.position.y);
    public Plant Plant;
    public bool HasPlant;

    private Moisture _moisture;
    public EffectComponent[] GetEffectsComponents() => _effectsContainer.GetComponents<EffectComponent>();
    public EffectComponent[] GetStatusComponents() => _statusesContainer.GetComponents<EffectComponent>();
    public void AddEffect(EffectAction effectAction, EffectGiver originGiver) => _effectsContainer.AddComponent<EffectComponent>().Initialize(effectAction, this, originGiver);
    public void AddCopiedStatus(EffectComponent effectToCopy) => _effectsContainer.AddComponent<EffectComponent>().CopyTo(effectToCopy);

    public void ChangeMoisture(int delta)
    {
        _moisture = (Moisture)Mathf.Clamp((float)_moisture + delta, 0, 4);
        UpdateSprite();
    }

    public void PlantCrop(PlantSO plantSO)
    {
        HasPlant = true;
        Plant.gameObject.SetActive(true);
        Plant.PlantCrop(plantSO);
    }

    public void HarvestCrop()
    {
        HasPlant = false;
        Plant.Harvest();
        Plant.gameObject.SetActive(false);
    }

    private void Awake()
    {
        _moisture = Moisture.Normal;
        UpdateSprite();
    }

    private void Start()
    {
        Plant plant = GetComponentInChildren<Plant>();
        if (plant != null)
        {
            Plant = plant;
            if (Plant.isActiveAndEnabled)
            {
                HasPlant = true;
            }
        }
    }

    private void UpdateSprite()
    {
        if (!Purchased)
        {
            _spriteRenderer.sprite = _covered;
            return;
        }

        _spriteRenderer.sprite = _moisture switch
        {
            Moisture.Desert => _desert,
            Moisture.Dry => _dry,
            Moisture.Wet => _wet,
            Moisture.Marsh => _marsh,
            _ => _normal
        };
    }
}