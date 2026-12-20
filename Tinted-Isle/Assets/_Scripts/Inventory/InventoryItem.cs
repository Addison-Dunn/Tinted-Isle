using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InventoryItem : MonoBehaviour, IPointerDownHandler
{
    public ItemInfo Info;
    [SerializeField] Image _image;
    [SerializeField] TextMeshProUGUI _textObj;
    public bool IsEmpty => Info == null;
    public bool IsFull => !Info.IsStackable || _stacks >= Info.MaxStacks;
    public int Stacks => _stacks;
    [NonSerialized] public InventoryManager InventoryManager;

    [SerializeField] int _stacks;

    private InputAction _pointerDelta;
    private InputAction _pointerPos;

    private Transform _originalParent;
    private InventorySlot _slot;
    
    private void Start()
    {
        _pointerDelta = InputSystem.actions.FindAction("PointerDelta");
        _pointerPos = InputSystem.actions.FindAction("PointerPos");

        InventoryManager = FindAnyObjectByType<InventoryManager>();

        _originalParent = transform.parent;
        _slot = _originalParent.GetComponent<InventorySlot>();

        if (!IsEmpty)
        {
            AddItem(Info, Mathf.Max(_stacks, 1));
        }
    }

    public void RemoveStack(int removeStackCount = 1)
    {
        _stacks -= removeStackCount;
        if (_stacks <= 0)
        {
            TakeItem();
        }
        UpdateItemCountText();
    }

    public void AddStack(int addedStackCount = 1)
    {
        _stacks += addedStackCount;
        UpdateItemCountText();
    }

    public void AddItem(ItemInfo item, int count = 1)
    {
        Info = item;

        _image.gameObject.SetActive(true);
        _image.sprite = Info.Sprite;

        _stacks = Mathf.Max(count, 1);
        UpdateItemCountText();
    }

    public ItemInfo TakeItem()
    {
        ItemInfo removedItem = Info;
        Info = null;

        _image.raycastTarget = true;
        _image.gameObject.SetActive(false);

        transform.SetParent(_originalParent);

        _textObj.text = "";

        if (InventoryManager.CarriedItem == this)
        {
            InventoryManager.SetCarriedItem(null);
        }

        return removedItem;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!InventoryManager.IsInventoryOpen)
        {
            InventoryManager.SetSelectedSlot(_originalParent.GetComponent<InventorySlot>());
            return;
        }

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            LeftClicking();
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            RightClicking();
        }
    }

    private void LeftClicking()
    {
        if (InventoryManager.CarriedItem == null) // Make this the carried item
        {
            _image.raycastTarget = false;
            InventoryManager.SetCarriedItem(this);
            return;
        }

        InventoryItem itemBeingGiven = InventoryManager.CarriedItem;
        if (itemBeingGiven.Info.Name == Info.Name && Info.IsStackable)
        {
            Stacking(itemBeingGiven);
        }
        else if (itemBeingGiven.Info.Name != Info.Name || !Info.IsStackable)
        {
            Swapping(itemBeingGiven);
        }
    }

    private void RightClicking()
    {
        if (InventoryManager.CarriedItem == null)
        {
            _image.raycastTarget = false;
            InventoryManager.SetCarriedItem(this);
            return;
        }
    }

    private void Swapping(InventoryItem itemBeingGiven)
    {
        int stacks1 = Stacks;
        int stacks2 = itemBeingGiven.Stacks;
        ItemInfo itemBeingGivenInfo = itemBeingGiven.TakeItem();
        ItemInfo itemCurrentlyInSlotInfo = TakeItem();
        itemBeingGiven.AddItem(itemCurrentlyInSlotInfo, stacks1);
        AddItem(itemBeingGivenInfo, stacks2);
    }

    private void Stacking(InventoryItem itemBeingGiven)
    {
        int amountOverMaxStacks = (itemBeingGiven.Stacks + Stacks) - Info.MaxStacks;
        bool willNotGoOverMaxStacks = (0 > amountOverMaxStacks);
        if (willNotGoOverMaxStacks)
        {
            AddStack(itemBeingGiven.Stacks);
            itemBeingGiven.TakeItem();
        }
        else
        {
            int difference = Info.MaxStacks - Stacks;
            AddStack(difference);
            itemBeingGiven.RemoveStack(difference);
        }
    }

    private void UpdateItemCountText()
    {
        string itemCountText = "";
        if (_stacks > 1)
        {
            itemCountText = _stacks.ToString();
        }
        _textObj.text = itemCountText;
    }
}
