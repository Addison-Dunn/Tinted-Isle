using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Progress;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public InventoryItem CarriedItem;
    public bool IsInventoryOpen; // ExpandInventoryControls is responsible for setting this
    public InventorySlot SelectedSlot => _allSlots[_selectedSlot];
    public Vector3 SendToHiddenInventoryPos => _expandInventoryButtonTransform.position;

    [SerializeField] InventorySlot[] _allSlots;
    [SerializeField] Transform _carryItemTransform;
    [SerializeField] Transform _hotbarSelectionTransform;
    [SerializeField] Vector2 _carriedItemOffset;
    [SerializeField] GameObject _inventoryItemPrefab;
    [SerializeField] Transform _expandInventoryButtonTransform;
    [SerializeField] Transform _droppedItemContainer;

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

    private InputAction[] _allNumInputs;
    #endregion

    private int _selectedSlot;

    public bool IsSlotAHotbarSlot(InventorySlot slot)
    {
        for (int i = 0; i < 10; i++)
        {
            if (slot == _allSlots[i])
            {
                return true;
            }
        }
        return false;
    }

    public void DropItemForPickup(ItemInfo itemInfo, Vector3 spawnPosition)
    {
        spawnPosition = Camera.main.WorldToScreenPoint(spawnPosition);
        GameObject droppedObject = Instantiate(_inventoryItemPrefab, spawnPosition, Quaternion.identity, _droppedItemContainer);

        InventoryItem droppedItem = droppedObject.GetComponent<InventoryItem>();
        droppedItem.AddItem(itemInfo);
        droppedItem.StartCoroutine(droppedItem.DropItem(1, 0.2f));
    }

    public void SetSelectedSlot(int slotNum)
    {
        if (slotNum > 10 || slotNum < 0 || slotNum == _selectedSlot)
        {
            return;
        }
        _selectedSlot = slotNum;
        _hotbarSelectionTransform.position = _allSlots[slotNum].transform.position;
    }

    public void SetSelectedSlot(InventorySlot slot)
    {
        for (int i = 0; i < 10; i++)
        {
            if (_allSlots[i] == slot)
            {
                SetSelectedSlot(i);
            }
        }
    }

    public void SetCarriedItem(InventoryItem item, int stacks)
    {
        if (item == null)
        {
            CarriedItem.TakeItem();
            return;
        }
        CarriedItem.AddItem(item.Info, stacks);
    }

    public void SelectedSlotWasUsed()
    {
        SelectedSlot.ItemWasUsed();
    }

    public bool CanItemFitIntoInventory(InventoryItem item, out InventorySlot slotToSendItemTo)
    {
        slotToSendItemTo = null;
        for (int i = 0; i < _allSlots.Length; i++)
        {
            InventorySlot slot = _allSlots[i];
            if (slot.CanItemBeAdded(item))
            {
                slotToSendItemTo = slot;
                return true;
            }
        }
        return false;
    }

    public bool AddToInventory(InventoryItem item)
    {
        for (int i = 0; i < _allSlots.Length; i++)
        {
            InventorySlot slot = _allSlots[i];
            if (slot.IsEmpty)
            {
                slot.GiveItemToThisSlot(item);
                return true;
            }
            else if (slot.CanItemBeAdded(item))
            {
                return true;
            }
        }
        return false;
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(this);
        }
    }

    private void Start()
    {
        _pointerPos = InputSystem.actions.FindAction("PointerPos");

        #region initializing InputActions
        _moveLeft = InputSystem.actions.FindAction("MoveLeftSlot");
        _moveRight = InputSystem.actions.FindAction("MoveRightSlot");
        _num1 = InputSystem.actions.FindAction("Num1");
        _num2 = InputSystem.actions.FindAction("Num2");
        _num3 = InputSystem.actions.FindAction("Num3");
        _num4 = InputSystem.actions.FindAction("Num4");
        _num5 = InputSystem.actions.FindAction("Num5");
        _num6 = InputSystem.actions.FindAction("Num6");
        _num7 = InputSystem.actions.FindAction("Num7");
        _num8 = InputSystem.actions.FindAction("Num8");
        _num9 = InputSystem.actions.FindAction("Num9");
        _num0 = InputSystem.actions.FindAction("Num0");

        _allNumInputs = new InputAction[] { _num1, _num2, _num3, _num4, _num5, _num6, _num7, _num8, _num9, _num0};
        #endregion
    }

    private void Update()
    {
        HandleCarriedItem();

        HandleInputsForHotbarSelection();
    }

    private void HandleInputsForHotbarSelection()
    {
        for (int i = 0; i < _allNumInputs.Length; i++)
        {
            if (_allNumInputs[i].WasPressedThisFrame())
            {
                SetSelectedSlot(i);
            }
        }
    }

    private void HandleCarriedItem()
    {
        if (CarriedItem.IsEmpty)
        {
            return;
        }

        CarriedItem.transform.position = _pointerPos.ReadValue<Vector2>() + _carriedItemOffset;
    }
}
