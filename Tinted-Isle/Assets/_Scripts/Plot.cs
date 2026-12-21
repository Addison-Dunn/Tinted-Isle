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
public enum PlotPosition
{
    Down,
    DownLeft,
    DownRight,
    Left,
    Middle,
    Right,
    Up,
    UpLeft,
    UpRight
}
public class Plot : MonoBehaviour
{
    [SerializeField] SpriteRenderer spriteRenderer;

    [SerializeField] PlotPosition plotPosition;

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
        UpdateSprite();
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
            spriteRenderer.sprite = PlotGrid.Instance.spriteRef.CoveredPlots[(int)plotPosition];
            return;
        }

        spriteRenderer.sprite = Moisture switch
        {
            Moisture.Desert => PlotGrid.Instance.spriteRef.Dry2Plots[(int)plotPosition],
            Moisture.Dry => PlotGrid.Instance.spriteRef.Dry1Plots[(int)plotPosition],
            Moisture.Wet => PlotGrid.Instance.spriteRef.Wet1Plots[(int)plotPosition],
            Moisture.Marsh => PlotGrid.Instance.spriteRef.Wet2Plots[(int)plotPosition],
            _ => PlotGrid.Instance.spriteRef.NormalPlots[(int)plotPosition]
        };
    }
}