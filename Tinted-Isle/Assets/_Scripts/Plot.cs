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
    [SerializeField] GameObject _effectsContainer;
    [SerializeField] GameObject _statusesContainer;

    public Moisture Moisture => _moisture;
    public Vector2Int Coords => new((int)transform.position.x, (int)transform.position.y);
    public EffectHolder Effects => _effectsContainer.GetComponent<EffectHolder>();
    public EffectHolder Statuses => _statusesContainer.GetComponent<EffectHolder>();
    public bool Purchased;
    public Plant Plant;
    public bool HasPlant;

    private Moisture _moisture;
    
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
            spriteRenderer.sprite = PlotGrid.Instance.spriteRef.CoveredPlots[(int)plotPosition];
            return;
        }

        _spriteRenderer.sprite = _moisture switch
        {
            Moisture.Desert => PlotGrid.Instance.spriteRef.Dry2Plots[(int)plotPosition],
            Moisture.Dry => PlotGrid.Instance.spriteRef.Dry1Plots[(int)plotPosition],
            Moisture.Wet => PlotGrid.Instance.spriteRef.Wet1Plots[(int)plotPosition],
            Moisture.Marsh => PlotGrid.Instance.spriteRef.Wet2Plots[(int)plotPosition],
            _ => PlotGrid.Instance.spriteRef.NormalPlots[(int)plotPosition]
        };
    }
}