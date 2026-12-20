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
    public PlantSO PlantSO;
    public bool IsStackable;
    public int MaxStacks;
}
