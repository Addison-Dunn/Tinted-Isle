using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class SeedItem : Item
{
    public PlantSO PlantSO;

    public SeedItem(ItemInfo info, PlantSO plantSO, int value) : base(info)
    {
        ID = info.ID + plantSO.name;
        PlantSO = plantSO;
        Sprite = plantSO.Seed;
        Value = value;
    }
}
