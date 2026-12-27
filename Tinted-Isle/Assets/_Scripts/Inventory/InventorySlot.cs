using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerDownHandler
{
    public bool IsEmpty => _item.IsEmpty;
    public Item ItemInfo => _item.Item;

    [SerializeField] protected InventoryItem _item;

    public void ReserveItemSpace(int stacksToReserve, string reservedItemName = "")
    {
        _item.ReservedStacks += stacksToReserve;
        _item.ReservedItemName = reservedItemName;
    }

    virtual public bool CanItemBeAdded(InventoryItem itemToAdd, out bool willStack)
    {
        willStack = false;
        if (!IsEmpty)
        {
            if (itemToAdd.Item.ID == _item.Item.ID && _item.Item.IsStackable)
            {
                int difference = (itemToAdd.Stacks + _item.Stacks + _item.ReservedStacks) - ItemInfo.MaxStacks;
                bool canStack = difference <= 0;
                willStack = true;
                return canStack;
            }
            return false;
        }

        if (_item.ReservedItemName == "" || itemToAdd.Item.ID == _item.ReservedItemName)
        {
            return true;
        }
        return false;
    }

    public void ItemWasUsed()
    {
        _item.ItemWasUsed();
    }

    virtual public bool AddItemToThisSlot(InventoryItem item)
    {
        if (IsEmpty)
        {
            _item.AddItem(item.Item, item.Stacks);
            return true;
        }
        else if (CanItemBeAdded(item, out _))
        {
            _item.AddStack(item.Stacks);
            return true;
        }
        return false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        InventoryManager inventory = InventoryManager.Instance;
        if (!inventory.IsInventoryOpen)
        {
            inventory.SetSelectedSlot(this);
            return;
        }

        InventoryItem itemBeingGiven = inventory.CarriedItem;

        if (IsEmpty)
        {
            if (itemBeingGiven.IsEmpty)
            {
                return;
            }
            else
            {
                HandleDepositingIntoSlot(itemBeingGiven, eventData, inventory);
            }
            return;
        }

        if (itemBeingGiven.IsEmpty)
        {
            HandleRetrievingFromSlot(itemBeingGiven, eventData, inventory);
        }
        else
        {
            HandleStackingAndSwapping(itemBeingGiven, eventData, inventory);
        }
    }

    virtual protected void HandleDepositingIntoSlot(InventoryItem itemBeingGiven, PointerEventData eventData, InventoryManager inventory)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            int stacks = itemBeingGiven.Stacks;
            _item.AddItem(itemBeingGiven.TakeItem(), stacks);
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (itemBeingGiven.Item.IsStackable && itemBeingGiven.Stacks > 1)
            {
                _item.AddItem(itemBeingGiven.Item);
                itemBeingGiven.RemoveStack();
            }
            else
            {
                _item.AddItem(itemBeingGiven.TakeItem());
            }
        }
    }

    private void HandleRetrievingFromSlot(InventoryItem itemBeingGiven, PointerEventData eventData, InventoryManager inventory)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            inventory.SetCarriedItem(_item, _item.Stacks);
            _item.TakeItem();
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (!_item.Item.IsStackable || _item.Stacks == 1)
            {
                inventory.SetCarriedItem(_item, _item.Stacks);
                _item.TakeItem();
            }
            else
            {
                int halfStacks = _item.Stacks / 2;
                inventory.SetCarriedItem(_item, halfStacks);
                _item.RemoveStack(halfStacks);
            }
        }
    }

    private void HandleStackingAndSwapping(InventoryItem itemBeingGiven, PointerEventData eventData, InventoryManager inventory)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (itemBeingGiven.Item.ID == _item.Item.ID && _item.Item.IsStackable)
            {
                Stacking(itemBeingGiven);
            }
            else
            {
                Swapping(itemBeingGiven);
            }
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (itemBeingGiven.Item.ID == _item.Item.ID && itemBeingGiven.Item.IsStackable && !_item.IsFull)
            {
                _item.AddStack();
                itemBeingGiven.RemoveStack();
            }
        }
    }

    private void Stacking(InventoryItem itemBeingGiven)
    {
        int amountOverMaxStacks = (itemBeingGiven.Stacks + _item.Stacks + _item.ReservedStacks) - ItemInfo.MaxStacks;
        bool canStack = (0 > amountOverMaxStacks);
        if (canStack)
        {
            _item.AddStack(itemBeingGiven.Stacks);
            itemBeingGiven.TakeItem();
        }
        else
        {
            int difference = _item.Item.MaxStacks - _item.Stacks;
            _item.AddStack(difference);
            itemBeingGiven.RemoveStack(difference);
        }
    }

    private void Swapping(InventoryItem itemBeingGiven)
    {
        int stacks1 = _item.Stacks;
        int stacks2 = itemBeingGiven.Stacks;
        Item itemBeingGivenInfo = itemBeingGiven.TakeItem();
        Item itemCurrentlyInSlotInfo = _item.TakeItem();
        itemBeingGiven.AddItem(itemCurrentlyInSlotInfo, stacks1);
        _item.AddItem(itemBeingGivenInfo, stacks2);
    }
}