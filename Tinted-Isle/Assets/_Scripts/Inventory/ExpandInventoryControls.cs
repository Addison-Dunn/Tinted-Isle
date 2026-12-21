using UnityEngine;
using UnityEngine.InputSystem;

public class ExpandInventoryControls : MonoBehaviour
{
    public bool IsInventoryOpen;
    [SerializeField] GameObject _expandedInventory;
    [SerializeField] ExpandInventoryAnimation _animation;

    private InputAction _toggleInventoryBind;
    private InputAction _pauseButtonBind;
    // in the future maybe, if the UI pause button is clickable, make it so pausing will check if
    // the inventory is open and if so, closes the inventory.
    // it just feels natural that way but also then we don't have massive UI panels overlapping.

    
    public void ToggleExpandedInventory()
    {
        _expandedInventory.SetActive(!_expandedInventory.activeSelf);
        IsInventoryOpen = _expandedInventory.activeSelf;
        _animation.OnClick(IsInventoryOpen);
    }

    private void Awake()
    {
        _toggleInventoryBind = InputSystem.actions.FindAction("ExpandInventory");
        _pauseButtonBind = InputSystem.actions.FindAction("Pause"); // for later
    }

    private void Start()
    {
        IsInventoryOpen = _expandedInventory.activeSelf;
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
