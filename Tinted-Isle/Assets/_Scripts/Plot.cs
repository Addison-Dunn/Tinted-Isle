using UnityEngine;

public enum Moisture
{
    Desert,
    Dry,
    Normal,
    Wet,
    Marsh
}

public class Plot : Effectable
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

    public void ChangeMoisture(int delta)
    {
        Moisture = (Moisture)Mathf.Clamp((float)Moisture + delta, 0, 4);
    }

    public void PlantCrop(PlantSO plantSO)
    {
        HasPlant = true;
        Plant.gameObject.SetActive(true);
        Plant.SendToGardenPlot(gameObject, true, this, plantSO);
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
        GameManager gameManager = FindFirstObjectByType<GameManager>();
        gameManager.UpdateGrowth.AddListener(WhenGrowthHappens);
        gameManager.BeforeUpdateGrowth.AddListener(BeforeGrowthHappens);
    }

    private void BeforeGrowthHappens() // called the frame before growth
    {
        EffectGiver[] giverComponents = GetComponentsInChildren<EffectGiver>();
        for (int i = 0; i < giverComponents.Length; i++)
        {
            giverComponents[i].BeforeDayStart();
        }
    }

    private void WhenGrowthHappens()
    {
        if (Plant != null)
        {
            Plant.Grow();
        }

        EffectGiver[] giverComponents = GetComponentsInChildren<EffectGiver>();
        for (int i = 0; i < giverComponents.Length; i++)
        {
            giverComponents[i].DayStarted();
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