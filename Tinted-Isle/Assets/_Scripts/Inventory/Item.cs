using UnityEngine;

public class Item
{
    public string ID;
    public ItemType Type;
    public bool IsStackable;
    public int MaxStacks;

    public Sprite Sprite;
    public int Value;

    public Item(ItemInfo info)
    {
        ID = info.ID;
        Type = info.Type;
        IsStackable = info.IsStackable;
        MaxStacks = info.MaxStacks;
        Sprite = info.Sprite;
    }
}
