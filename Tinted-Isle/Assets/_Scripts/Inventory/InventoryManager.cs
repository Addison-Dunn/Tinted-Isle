using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] InventorySlot[] _allSlots;

    public void AddItem(ItemNew item)
    {
        for (int i = 0; i < _allSlots.Length; i++)
        {
            InventorySlot slot = _allSlots[i];
            if (slot.IsEmpty)
            {
                AddNewItem(item, slot);
                return;
            }
        }
    }

    private void AddNewItem(ItemNew item, InventorySlot slot)
    {
        slot.GiveItem(item);
    }
}
