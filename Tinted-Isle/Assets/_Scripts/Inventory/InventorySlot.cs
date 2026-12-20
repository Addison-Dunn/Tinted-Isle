using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerDownHandler
{
    public bool IsEmpty => _inventoryItem.IsEmpty;
    public ItemInfo ItemInfo => _inventoryItem.Info;

    [SerializeField] InventoryItem _inventoryItem;

    private InventoryManager _inventoryManager => _inventoryItem.InventoryManager;

    public void ItemInSlotWasUsed()
    {
        _inventoryItem.RemoveStack();
    }

    public void GiveItemToThisSlot(ItemInfo item)
    {
        _inventoryItem.AddItem(item);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!_inventoryManager.IsInventoryOpen)
        {
            _inventoryManager.SetSelectedSlot(this);
            return;
        }

        InventoryItem itemBeingGiven = _inventoryManager.CarriedItem;
        if (itemBeingGiven == null)
        {
            return;
        }

        if (IsEmpty || itemBeingGiven == _inventoryItem)
        {
            _inventoryItem.AddItem(itemBeingGiven.TakeItem(), itemBeingGiven.Stacks);
            _inventoryManager.SetCarriedItem(null);
        }
    }
}