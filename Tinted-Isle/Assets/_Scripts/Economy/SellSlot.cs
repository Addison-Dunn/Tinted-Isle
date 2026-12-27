using UnityEngine;
using UnityEngine.EventSystems;

public class SellSlot : InventorySlot
{
    public override bool CanItemBeAdded(InventoryItem itemToAdd, out bool willStack)
    {
        if(itemToAdd.Item.Type == ItemType.Tool)
        {
            willStack = false;
            return false;
        }
        return base.CanItemBeAdded(itemToAdd, out willStack);
    }
    override public bool AddItemToThisSlot(InventoryItem item)
    {
        if (CanItemBeAdded(item, out _))
        {
            if (IsEmpty)
            {
                _item.AddItem(item.Item, item.Stacks);
            }
            else
            {
                _item.AddStack(item.Stacks);
            }
            return true;
        }
        return false;
    }

    override protected void HandleDepositingIntoSlot(InventoryItem itemBeingGiven, PointerEventData eventData, InventoryManager inventory)
    {
        if(!CanItemBeAdded(itemBeingGiven, out _))
        {
            return;
        }
        base.HandleDepositingIntoSlot(itemBeingGiven, eventData, inventory);
    }

    public InventoryItem GetItem()
    {
        return _item;
    }
}
