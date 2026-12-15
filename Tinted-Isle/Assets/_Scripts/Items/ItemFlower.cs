using UnityEngine;

public class ItemFlower : Item
{
    [Header("Flower")]
    [Tooltip("ScriptableObject of the Plant")]
    public PlantSO PlantSO;
    [Tooltip("Sell value of the flower")]
    public int Value;

    override protected void Start()
    {
        base.Start();
        if (PlantSO != null)
        {
            sr.sprite = PlantSO.flower;
            Value = PlantSO.Value;
            identifier += PlantSO.name;
        }
    }
}
