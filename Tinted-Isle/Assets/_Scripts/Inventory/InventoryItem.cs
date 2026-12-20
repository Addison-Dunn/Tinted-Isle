using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Random = UnityEngine.Random;

public class InventoryItem : MonoBehaviour, IPointerDownHandler
{
    public ItemInfo Info;
    [SerializeField] Image _image;
    [SerializeField] TextMeshProUGUI _textObj;
    public bool IsEmpty => Info == null;
    public bool IsFull => !Info.IsStackable || _stacks >= Info.MaxStacks;
    public int Stacks => _stacks;
    public int ReservedStacks; // when an item is dropped, it'll reserve stacks during the pickup animation
    public string ReservedItemName;
    [NonSerialized] public InventoryManager InventoryManager;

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
            AddItem(Info, Mathf.Max(_stacks, 1));
        }
    }

    public void ItemWasUsed()
    {
        if (Info.IsStackable)
        {
            RemoveStack();
        }
        // Add something later if we have items that use durability/some other system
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

        _image.gameObject.SetActive(false);

        transform.SetParent(_originalParent);

        _textObj.text = "";
        _stacks = 0;

        return removedItem;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!InventoryManager.IsInventoryOpen)
        {
            InventoryManager.SetSelectedSlot(_originalParent.GetComponent<InventorySlot>());
            return;
        }

        InventoryItem itemBeingGiven = InventoryManager.CarriedItem;
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            LeftClicking(itemBeingGiven);
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            RightClicking(itemBeingGiven);
        }
    }

    private void LeftClicking(InventoryItem itemBeingGiven)
    {
        if (InventoryManager.CarriedItem.IsEmpty) // Make this the carried item
        {
            InventoryManager.SetCarriedItem(this, _stacks);
            TakeItem();
            return;
        }

        if (itemBeingGiven.Info.ID == Info.ID && Info.IsStackable)
        {
            Stacking(itemBeingGiven);
        }
        else if (itemBeingGiven.Info.ID != Info.ID || !Info.IsStackable)
        {
            Swapping(itemBeingGiven);
        }
    }

    private void RightClicking(InventoryItem itemBeingGiven)
    {
        if (InventoryManager.CarriedItem.IsEmpty)
        {
            if (!Info.IsStackable || Stacks == 1)
            {
                InventoryManager.SetCarriedItem(this, _stacks);
                TakeItem();
            }
            else
            {
                int halfStacks = Stacks / 2;
                InventoryManager.SetCarriedItem(this, halfStacks);
                RemoveStack(halfStacks);
            }
        }
        else if (itemBeingGiven.Info.ID == Info.ID)
        {
            if (itemBeingGiven.Info.IsStackable && !IsFull)
            {
                AddStack();
                itemBeingGiven.RemoveStack();
            }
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


    // ANIMATIONS

    public IEnumerator DropItem(float magnitude, float duration)
    {
        Vector2 startPos = transform.position;
        Vector2 endPos = startPos + Random.insideUnitCircle * magnitude;

        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f).Evaluate(t);

            transform.position = Vector2.Lerp(startPos, endPos, t);
            yield return null;
        }
        transform.position = endPos;
        yield return new WaitForSeconds(0.2f);

        if (InventoryManager.Instance.CanItemFitIntoInventory(this, out InventorySlot targetSlot))
        {
            targetSlot.ReserveItemSpace(_stacks, Info.ID);
            StartCoroutine(SendToContainerLerped(targetSlot, 0.5f));
        }
    }

    public IEnumerator SendToContainerLerped(InventorySlot targetSlot, float duration)
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, -3);
        Vector3 startPos = transform.position;
        Vector3 endPos = targetSlot.transform.position;

        InventoryManager inventory = InventoryManager.Instance;

        bool sendingToHotbarSlot = inventory.IsSlotAHotbarSlot(targetSlot);
        if (!inventory.IsInventoryOpen && !sendingToHotbarSlot)
        {
            endPos = inventory.SendToHiddenInventoryPos;
        }
        startPos.z = -2.25f;
        endPos.z = -2.25f;

        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f).Evaluate(t);

            transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
        transform.position = endPos;

        targetSlot.ReserveItemSpace(-_stacks);
        targetSlot.GiveItemToThisSlot(this);

        yield return StartCoroutine(SendItemToInventoryEffect(gameObject, 0.3f, sendingToHotbarSlot));
    }

    public IEnumerator SendItemToInventoryEffect(GameObject targetItem, float duration, bool targetIsHotbar)
    {
        float elapsed = 0;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float scale;
            if (!InventoryManager.Instance.IsInventoryOpen && !targetIsHotbar)
            {
                scale = Library.Instance.itemShrink.Evaluate(t);
            }
            else
            {
                scale = Library.Instance.itemBounce.Evaluate(t);
            }
            targetItem.transform.localScale = new Vector3(scale, scale, scale);
            yield return null;
        }

        targetItem.transform.localScale = new Vector3(1, 1, 1);

        Destroy(gameObject);
    }
}
