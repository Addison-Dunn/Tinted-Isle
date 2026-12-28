using UnityEngine;

public class FlowerItem : Item
{
    public PlantSO PlantSO;

    public FlowerItem(ItemInfo info, PlantSO plantSO, int value) : base(info)
    {
        ID = info.ID + plantSO.name;
        PlantSO = plantSO;
        Sprite = plantSO.Flower;
        Value = value;
    }
}
