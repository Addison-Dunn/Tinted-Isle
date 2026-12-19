using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    public bool IsEmpty => _inventoryItem.IsEmpty;

    [SerializeField] InventoryItem _inventoryItem;

    private InventoryManager _inventoryManager => _inventoryItem.InventoryManager;

    public void GiveItem(ItemNew item)
    {
        _inventoryItem.AddItem(item);
    }

    /*public void OnDrop(PointerEventData eventData)
    {
        if (IsEmpty)
        {
            InventoryItem item = eventData.pointerDrag.GetComponent<InventoryItem>();
            GiveItem(item.TakeItem());
        }
    }*/

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_inventoryManager.CarriedItem == null)// || _inventoryItem.IsFull)
        {
            return;
        }

        GiveItem(_inventoryManager.CarriedItem.TakeItem());
        _inventoryManager.CarriedItem = null;
    }
}