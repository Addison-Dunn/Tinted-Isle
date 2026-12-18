using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Image Image;
    [DoNotSerialize] public bool IsEmpty => _item == null;

    [SerializeField] ItemNew _item;

    private InputAction _pointerDelta;
    private InputAction _pointerPos;

    private Transform _originalParent;
    
    void Start()
    {
        _pointerDelta = InputSystem.actions.FindAction("PointerDelta");
        _pointerPos = InputSystem.actions.FindAction("PointerPos");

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
        Image.gameObject.SetActive(false);
        return removedItem;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Image.raycastTarget = false;
        transform.SetParent(transform.root);
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = _pointerPos.ReadValue<Vector2>();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Image.raycastTarget = true;
        transform.SetParent(_originalParent);
    }
}
