using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    public bool IsEmpty => _inventoryItem.IsEmpty;

    [SerializeField] InventoryItem _inventoryItem;

    public void GiveItem(ItemNew item)
    {
        _inventoryItem.AddItem(item);
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (IsEmpty)
        {
            InventoryItem item = eventData.pointerDrag.GetComponent<InventoryItem>();
            GiveItem(item.TakeItem());
        }
    }
}