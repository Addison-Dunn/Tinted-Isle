using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Progress;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [SerializeField] ItemInfo[] _testItems;
    [SerializeField] PlantSO[] _testSeeds;
    [SerializeField] PlantSO[] _testFlowers;

    public InventoryItem CarriedItem;
    public bool IsInventoryOpen => _inventoryControls.IsInventoryOpen;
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
    private InputAction _scrollWheel;

    private InputAction[] _allNumInputs;
    #endregion

    private ExpandInventoryControls _inventoryControls;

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

    public void DropItemForPickup(Item item, Vector3 spawnPosition)
    {
        spawnPosition = Camera.main.WorldToScreenPoint(spawnPosition);
        GameObject droppedObject = Instantiate(_inventoryItemPrefab, spawnPosition, Quaternion.identity, _droppedItemContainer);

        InventoryItem droppedItem = droppedObject.GetComponent<InventoryItem>();
        droppedItem.AddItem(item);
        droppedItem.DropAndPickup().DoNotAwait();
    }

    public void SetSelectedSlot(InventorySlot slot) // public version of the private method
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
        CarriedItem.AddItem(item.Item, stacks);
    }

    public void SelectedSlotWasUsed()
    {
        SelectedSlot.ItemWasUsed();
    }

    public bool CanItemFitIntoInventory(InventoryItem item, out InventorySlot slotToSendItemTo)
    {
        slotToSendItemTo = null;
        // Check for a stackable item in inventory first
        for (int i = 0; i < _allSlots.Length; i++)
        {
            InventorySlot slot = _allSlots[i];
            if (slot.CanItemBeAdded(item, out bool willStack))
            {
                if (willStack)
                {
                    slotToSendItemTo = slot;
                    return true;
                }
            }
        }
        // Then check for any available slot
        for (int i = 0; i < _allSlots.Length; i++)
        {
            InventorySlot slot = _allSlots[i];
            if (slot.CanItemBeAdded(item, out _))
            {
                slotToSendItemTo = slot;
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
        #region initializing InputActions
        _pointerPos = InputSystem.actions.FindAction("PointerPos");
        _moveLeft = InputSystem.actions.FindAction("MoveLeftSlot");
        _moveRight = InputSystem.actions.FindAction("MoveRightSlot");
        _scrollWheel = InputSystem.actions.FindAction("Scroll");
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

        _inventoryControls = _expandInventoryButtonTransform.GetComponent<ExpandInventoryControls>();

        GiveTestItems();
    }

    private void GiveTestItems()
    {
        GameManager gameManager = FindAnyObjectByType<GameManager>();

        for (int i = 0; i < _testItems.Length; i++)
        {
            SpawnItemAsStack(new(_testItems[i]));
        }

        for (int i = 0; i < _testSeeds.Length; i++)
        {
            SpawnItemAsStack(new SeedItem(gameManager.EmptySeedItem, _testSeeds[i], 1));
        }

        for (int i = 0; i < _testFlowers.Length; i++)
        {
            SpawnItemAsStack(new FlowerItem(gameManager.EmptyFlowerItem, _testFlowers[i], 20));
        }

        void SpawnItemAsStack(Item item)
        {
            for (int x = 0; x < item.MaxStacks; x++)
            {
                DropItemForPickup(item, Vector3.zero);
            }
        }
    }

    private void Update()
    {
        HandleCarriedItem();

        HandleInputsForHotbarSelection();

        if (!_inventoryControls.IsInventoryOpen && !CarriedItem.IsEmpty)
        {
            ResetCarriedItem();
        }
    }

    private void ResetCarriedItem()
    {
        if (CanItemFitIntoInventory(CarriedItem, out InventorySlot targetSlot))
        {
            targetSlot.AddItemToThisSlot(CarriedItem);
            CarriedItem.TakeItem();
        }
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

        if (_moveRight.WasPressedThisFrame() || _scrollWheel.ReadValue<Vector2>().y < 0f)
        {
            SetSelectedSlot(_selectedSlot + 1);
        }
        if (_moveLeft.WasPressedThisFrame() || _scrollWheel.ReadValue<Vector2>().y > 0f)
        {
            SetSelectedSlot(_selectedSlot - 1);
        }
    }

    private void SetSelectedSlot(int slotNum)
    {
        if (slotNum > 9 || slotNum < 0 || slotNum == _selectedSlot)
        {
            return;
        }
        _selectedSlot = slotNum;

        HotbarSelectionAnimation(_allSlots[slotNum].transform.position).DoNotAwait();
    }

    private async Task HotbarSelectionAnimation(Vector3 targetPos)
    {
        Vector3 startPos = _hotbarSelectionTransform.position;
        
        float elapsed = 0f;
        float duration = 0.2f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f).Evaluate(t);

            _hotbarSelectionTransform.position = Vector3.Lerp(startPos, targetPos, t);

            await Awaitable.NextFrameAsync();
        }
        _hotbarSelectionTransform.position = targetPos;
    }

    private void HandleCarriedItem()
    {
        if (CarriedItem.IsEmpty)
        {
            return;
        }

        CarriedItem.transform.position = _pointerPos.ReadValue<Vector2>() + _carriedItemOffset;
    }

    private void OnValidate()
    {

    }
}
