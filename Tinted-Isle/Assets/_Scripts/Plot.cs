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
        FindFirstObjectByType<GameManager>().UpdateGrowth.AddListener(WhenGrowthHappens);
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