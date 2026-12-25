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
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] GameObject _effectsContainer;
    [SerializeField] GameObject _statusesContainer;
    [SerializeField] Sprite covered;
    [SerializeField] Sprite desert;
    [SerializeField] Sprite dry;
    [SerializeField] Sprite normal;
    [SerializeField] Sprite wet;
    [SerializeField] Sprite marsh;

    public Moisture Moisture { get => moisture; set { moisture = value; UpdateSprite(); } }
    [SerializeField] Moisture moisture;
    public bool Purchased;
    public Vector2Int Coords => new((int)transform.position.x, (int)transform.position.y);
    public Plant Plant;
    public bool HasPlant;

    public Effect[] GetEffects() => _effectsContainer.GetComponents<Effect>();
    public Effect[] GetStatuses() => _statusesContainer.GetComponents<Effect>();
    public void AddEffect(EffectDefinition effectDef, EffectGiver originGiver) => _effectsContainer.AddComponent<Effect>().Initialize(effectDef, this, originGiver);
    public void AddCopiedStatus(Effect effectToCopy) => _effectsContainer.AddComponent<Effect>().CopyTo(effectToCopy);

    public void ClearAllEffects()
    {
        Effect[] allEffects = GetEffects();
        for (int i = 0; i < allEffects.Length; i++)
        {
            allEffects[i].RemoveEffect();
        }
    }

    public void ChangeMoisture(int delta)
    {
        Moisture = (Moisture)Mathf.Clamp((float)Moisture + delta, 0, 4);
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
            spriteRenderer.sprite = covered;
            return;
        }

        spriteRenderer.sprite = Moisture switch
        {
            Moisture.Desert => desert,
            Moisture.Dry => dry,
            Moisture.Wet => wet,
            Moisture.Marsh => marsh,
            _ => normal
        };
    }
}