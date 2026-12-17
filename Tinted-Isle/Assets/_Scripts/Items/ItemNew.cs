using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ItemNew : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private InputAction _pointerDelta;
    private InputAction _pointerPos;

    public Image Image;
    public Transform ParentAfterDrag;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _pointerDelta = InputSystem.actions.FindAction("PointerDelta");
        _pointerPos = InputSystem.actions.FindAction("PointerPos");
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Image.raycastTarget = false;
        ParentAfterDrag = transform.parent;
        transform.SetParent(transform.root);
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = _pointerPos.ReadValue<Vector2>();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Image.raycastTarget = true;
        transform.SetParent(ParentAfterDrag);
    }
}
