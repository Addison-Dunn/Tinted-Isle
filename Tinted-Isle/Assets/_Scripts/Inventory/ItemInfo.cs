using UnityEngine;
using UnityEngine.Tilemaps;

public enum ItemType
{
    Seed,
    Tool,
    Flower
}

[CreateAssetMenu(menuName = "Item")]
public class ItemInfo : ScriptableObject
{
    public string ID;
    public Sprite Sprite;
    public ItemType Type;
    public PlantSO PlantSO; //only used for seeds/flowers
    public int AddedValue = 0; //only for flowers, only the added bonus the plant had when it was harvested.
    public bool IsStackable;
    public int MaxStacks;
}
