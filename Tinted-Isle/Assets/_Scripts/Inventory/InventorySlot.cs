using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerDownHandler
{
    public bool IsEmpty => Item.IsEmpty;
    public ItemInfo ItemInfo => Item.Info;

    public InventoryItem Item;

    private InventoryManager _inventoryManager => Item.InventoryManager;

    public void ReserveItemSpace(int stacksToReserve, string reservedItemName = "")
    {
        Item.ReservedStacks += stacksToReserve;
        Item.ReservedItemName = reservedItemName;
    }

    public bool CanItemBeAdded(InventoryItem itemToAdd)
    {
        if (!IsEmpty)
        {
            if (itemToAdd.Info.ID == Item.Info.ID && Item.Info.IsStackable)
            {
                int difference = (itemToAdd.Stacks + Item.Stacks + Item.ReservedStacks) - ItemInfo.MaxStacks;
                bool canStack = difference <= 0;
                return canStack;
            }
            return false;
        }

        if (Item.ReservedItemName == "")
        {
            return true;
        }
        if (itemToAdd.Info.ID == Item.ReservedItemName)
        {
            return true;
        }
        return false;
    }

    public void ItemWasUsed()
    {
        Item.ItemWasUsed();
    }

    public void GiveItemToThisSlot(ItemInfo item)
    {
        Item.AddItem(item);
    }

    public void GiveItemToThisSlot(InventoryItem item)
    {
        if (IsEmpty)
        {
            Item.AddItem(item.Info, item.Stacks);
        }
        else if (CanItemBeAdded(item))
        {
            Item.AddStack(item.Stacks);
            item.TakeItem();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!_inventoryManager.IsInventoryOpen)
        {
            _inventoryManager.SetSelectedSlot(this);
            return;
        }

        InventoryItem itemBeingGiven = _inventoryManager.CarriedItem;
        if (itemBeingGiven.IsEmpty)
        {
            return;
        }

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            LeftCLicking(itemBeingGiven);
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            RightClicking(itemBeingGiven);
        }
    }

    private void LeftCLicking(InventoryItem itemBeingGiven)
    {
        int stacks = itemBeingGiven.Stacks;
        Item.AddItem(itemBeingGiven.TakeItem(), stacks);
    }

    private void RightClicking(InventoryItem itemBeingGiven)
    {
        if (itemBeingGiven.Info.IsStackable && itemBeingGiven.Stacks > 1)
        {
            Item.AddItem(itemBeingGiven.Info);
            itemBeingGiven.RemoveStack();
        }
        else
        {
            Item.AddItem(itemBeingGiven.TakeItem());
        }
    }
}