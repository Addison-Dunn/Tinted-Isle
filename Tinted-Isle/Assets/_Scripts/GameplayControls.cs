using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.U2D;

public class GameplayControls : MonoBehaviour
{
    [Header("Inventory Manager")]
    [SerializeField] InventoryManager _inventoryManager;
    [Header("Mouse cursor sprites")]
    [SerializeField] Texture2D _handPoint;
    [SerializeField] Texture2D _handWithTrowel;
    [SerializeField] Texture2D _shearsOpen;
    [SerializeField] Texture2D _shovel;
    [Header("Other")]
    [SerializeField] Transform _carryShovelTransform;

    private InputAction _mousePos;
    private InputAction _primarySelect;
    private InputAction _secondarySelect;
    private Texture2D _currentCursor;

    private int _plotLayerMask;

    private void Start()
    {
        _mousePos = InputSystem.actions.FindAction("PointerPos");
        _primarySelect = InputSystem.actions.FindAction("Select");
        _secondarySelect = InputSystem.actions.FindAction("SecondarySelect");

        _plotLayerMask = LayerMask.GetMask("Plot");

        Cursor.SetCursor(_handPoint, new(11f, 10f), CursorMode.Auto);
    }

    private void Update()
    {
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(_mousePos.ReadValue<Vector2>());
        _carryShovelTransform.position = worldPos;

        if (!_inventoryManager.IsInventoryOpen)
        {
            ItemInfo itemInUse = _inventoryManager.SelectedSlot.ItemInfo;
            ChangeCursorDependingOnItemInUse(itemInUse);
            HandleGardeningControls(itemInUse, worldPos);
        }
        else
        {
            ChangeCursorToDefault();
        }
    }

    private void ChangeCursorDependingOnItemInUse(ItemInfo itemInUse)
    {
        if (itemInUse == null)
        {
            ChangeCursorToDefault();
            return;
        }

        bool spriteForItemExists = false;
        spriteForItemExists = ChangeCursorDependingOnItemInUse(itemInUse, "Shears", _shearsOpen, new Vector2(15f, 12f)) || spriteForItemExists;
        spriteForItemExists = ChangeCursorDependingOnItemInUse(itemInUse, "Shovel", _shovel, new Vector2(9f, 24f)) || spriteForItemExists;
        spriteForItemExists = ChangeCursorDependingOnItemInUse(itemInUse, ItemType.Seed, _handWithTrowel, new Vector2(11f, 9f)) || spriteForItemExists;
        if (!spriteForItemExists)
        {
            ChangeCursorToDefault();
        }
    }

    private void ChangeCursorToDefault()
    {
        if (_currentCursor != _handPoint)
        {
            _currentCursor = _handPoint;
            Cursor.SetCursor(_handPoint, new(11f, 10f), CursorMode.Auto);
        }
    }

    private bool ChangeCursorDependingOnItemInUse(ItemInfo itemInUse, string toolOrItemID, Texture2D cursor, Vector2 offset)
    {
        if (itemInUse.ID == toolOrItemID)
        {
            if (_currentCursor == cursor)
            {
                return true;
            }
            _currentCursor = cursor;
            Cursor.SetCursor(cursor, offset, CursorMode.Auto);
            return true;
        }
        return false;
    }

    private bool ChangeCursorDependingOnItemInUse(ItemInfo itemInUse, ItemType type, Texture2D cursor, Vector2 offset)
    {
        if (itemInUse.Type == type)
        {
            if (_currentCursor == cursor)
            {
                return true;
            }
            _currentCursor = cursor;
            Cursor.SetCursor(cursor, offset, CursorMode.Auto);
            return true;
        }
        return false;
    }

    private void HandleGardeningControls(ItemInfo itemInUse, Vector2 worldPos)
    {
        if (_primarySelect.WasPressedThisFrame())
        {
            Collider2D hit = Physics2D.OverlapPoint(worldPos, _plotLayerMask);
            if (hit == null || _inventoryManager.SelectedSlot.IsEmpty || !hit.TryGetComponent<Plot>(out Plot plot))
            {
                return;
            }

            switch (itemInUse.Type)
            {
                case ItemType.Seed:
                    HandleUsingSeedItem(itemInUse, plot);
                    break;
                case ItemType.Tool:
                    HandleUsingTool(itemInUse, plot);
                    break;
                case ItemType.Flower:
                    break;
                default:
                    break;
            }
        }
    }

    private void HandleUsingTool(ItemInfo item, Plot plot)
    {
        if (item.ID == "Shears")
        {
            if (plot.HasPlant)
            {
                plot.HarvestCrop();
                _inventoryManager.SelectedSlotWasUsed();
            }
        }
        if (item.ID == "Shovel")
        {
            if (plot.HasPlant)
            {
                if (_carryShovelTransform.childCount == 0) // if the shovel isn't holding a flower
                {
                    plot.HasPlant = false;
                    plot.Plant.PickUp(plot, _carryShovelTransform);
                }
            }
            else if (_carryShovelTransform.childCount > 0)// if shovel is holding a flower
            {
                plot.HasPlant = true;
                Plant heldFlower = _carryShovelTransform.GetComponentInChildren<Plant>();
                plot.Plant.gameObject.SetActive(true);
                heldFlower.SendToGardenPlot(plot.gameObject, false, plot, heldFlower.PlantSO);
            }
        }
    }

    private void HandleUsingSeedItem(ItemInfo item, Plot plot)
    {
        if (!plot.HasPlant)
        {
            plot.PlantCrop(item.PlantSO);
            _inventoryManager.SelectedSlotWasUsed();
        }
    }
}
