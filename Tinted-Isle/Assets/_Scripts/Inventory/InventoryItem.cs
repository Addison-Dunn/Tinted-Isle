using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InventoryItem : MonoBehaviour, IPointerClickHandler
{
    public Image Image;
    [DoNotSerialize] public bool IsEmpty => _item == null;
    public bool IsFull => !_item.IsStackable || _stacks >= _item.MaxStacks;
    [DoNotSerialize] public InventoryManager InventoryManager;

    [SerializeField] ItemNew _item;
    [SerializeField] int _stacks;

    private InputAction _pointerDelta;
    private InputAction _pointerPos;

    private Transform _originalParent;
    
    private void Start()
    {
        _pointerDelta = InputSystem.actions.FindAction("PointerDelta");
        _pointerPos = InputSystem.actions.FindAction("PointerPos");

        InventoryManager = FindAnyObjectByType<InventoryManager>();

        _originalParent = transform.parent;

        if (!IsEmpty)
        {
            AddItem(_item);
        }
    }

    public void AddItem(ItemNew item)
    {
        _item = item;

        Image.gameObject.SetActive(true);
        Image.sprite = _item.Sprite;
    }

    public ItemNew TakeItem()
    {
        ItemNew removedItem = _item;
        _item = null;
        Image.raycastTarget = true;
        Image.gameObject.SetActive(false);
        transform.SetParent(_originalParent);
        return removedItem;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // make something specific for right clicking eventually

        Debug.Log("clicked, thank you");
        if (IsEmpty)
        {
            return;
        }

        Image.raycastTarget = false;
        InventoryManager.SetCarriedItem(this);
    }

    /*public void OnBeginDrag(PointerEventData eventData)
    {
        
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = _pointerPos.ReadValue<Vector2>();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Image.raycastTarget = true;
        transform.SetParent(_originalParent);
    }*/
}
