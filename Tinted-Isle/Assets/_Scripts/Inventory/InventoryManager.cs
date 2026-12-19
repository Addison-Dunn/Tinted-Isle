using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryManager : MonoBehaviour
{
    public InventoryItem CarriedItem;

    [SerializeField] InventorySlot[] _allSlots;
    [SerializeField] Transform _carryItemTransform;

    #region binds
    private InputAction _pointerPos;
    private InputAction _num1;
    private InputAction _num2;
    private InputAction _num3;
    private InputAction _num4;
    private InputAction _num5;
    private InputAction _num6;
    private InputAction _num7;
    private InputAction _num8;
    private InputAction _num9;
    private InputAction _num0;
    private InputAction _moveRight;
    private InputAction _moveLeft;
    #endregion

    private int _selectedSlot;

    public void SetCarriedItem(InventoryItem item)
    {
        if (CarriedItem != null)
        {
            item.AddItem(CarriedItem.TakeItem());
        }

        CarriedItem = item;
        item.transform.SetParent(_carryItemTransform);
    }

    public bool AddToInventory(ItemNew item)
    {
        for (int i = 0; i < _allSlots.Length; i++)
        {
            InventorySlot slot = _allSlots[i];
            if (slot.IsEmpty)
            {
                AddNewItem(item, slot);
                return true;
            }
        }
        return false;
    }

    private void Start()
    {
        _pointerPos = InputSystem.actions.FindAction("PointerPos");
    }

    private void Update()
    {
        if (CarriedItem == null)
        {
            return;
        }

        CarriedItem.transform.position = _pointerPos.ReadValue<Vector2>();
    }

    private void AddNewItem(ItemNew item, InventorySlot slot)
    {
        slot.GiveItem(item);
    }
}
