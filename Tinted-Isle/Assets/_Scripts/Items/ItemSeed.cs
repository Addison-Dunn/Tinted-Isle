using UnityEngine;

public class ItemSeed : Item
{
    [Header("Seed")]
    [Tooltip("ScriptableObject of the Plant")]
    public PlantSO PlantSO;

    override protected void Start()
    {
        base.Start();
        if (PlantSO != null)
        {
            sr.sprite = PlantSO.seed;
            identifier += PlantSO.name;
        }
    }
}
