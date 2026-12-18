using UnityEngine;
using UnityEngine.Tilemaps;

public enum ItemType
{
    Seed,
    Tool,
    Flower
}

[CreateAssetMenu(menuName = "Item")]
public class ItemNew : ScriptableObject
{
    public Sprite Sprite;
    public ItemType Type;
    public bool IsStackable;
}
