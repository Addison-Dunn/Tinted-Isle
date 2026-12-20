using UnityEngine;
using UnityEngine.InputSystem;

public class GameplayControls : MonoBehaviour
{
    [SerializeField] InventoryManager _inventoryManager;

    private InputAction _mousePos;
    private InputAction _primarySelect;
    private InputAction _secondarySelect;

    private int _plotLayerMask;

    private void Start()
    {
        _mousePos = InputSystem.actions.FindAction("PointerPos");
        _primarySelect = InputSystem.actions.FindAction("Select");
        _secondarySelect = InputSystem.actions.FindAction("SecondarySelect");

        _plotLayerMask = LayerMask.GetMask("Plot");
    }

    private void Update()
    {
        if (!_inventoryManager.IsInventoryOpen)
        {
            HandleGardeningControls();
        }
    }

    private void HandleGardeningControls()
    {
        if (_primarySelect.WasPressedThisFrame())
        {
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(_mousePos.ReadValue<Vector2>());
            Collider2D hit = Physics2D.OverlapPoint(worldPos, _plotLayerMask);
            if (hit == null || _inventoryManager.SelectedSlot.IsEmpty || !hit.TryGetComponent<Plot>(out Plot plot))
            {
                return;
            }

            ItemInfo itemInUse = _inventoryManager.SelectedSlot.ItemInfo;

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
