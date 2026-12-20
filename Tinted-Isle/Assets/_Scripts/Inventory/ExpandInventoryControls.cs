using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExpandInventoryControls : MonoBehaviour
{
    [SerializeField] GameObject _expandedInventory;

    private InventoryManager _inventoryManager;

    private InputAction _toggleInventoryBind;
    private InputAction _pauseButtonBind;
    // in the future maybe, if the UI pause button is clickable, make it so pausing will check if
    // the inventory is open and if so, closes the inventory.
    // it just feels natural that way but also then we don't have massive UI panels overlapping.

    
    public void ToggleExpandedInventory()
    {
        _expandedInventory.SetActive(!_expandedInventory.activeSelf);
        _inventoryManager.IsInventoryOpen = _expandedInventory.activeSelf;
    }

    private void Awake()
    {
        _toggleInventoryBind = InputSystem.actions.FindAction("ExpandInventory");
        _pauseButtonBind = InputSystem.actions.FindAction("Pause"); // for later
    }

    private void Start()
    {
        _inventoryManager = FindAnyObjectByType<InventoryManager>();
        _inventoryManager.IsInventoryOpen = _expandedInventory.activeSelf;
    }

    private void OnEnable()
    {
        _toggleInventoryBind.performed += ToggleExpandedInventory;
    }

    private void OnDisable()
    {
        _toggleInventoryBind.performed -= ToggleExpandedInventory;
    }

    private void ToggleExpandedInventory(InputAction.CallbackContext context)
    {
        ToggleExpandedInventory();
    }
}
