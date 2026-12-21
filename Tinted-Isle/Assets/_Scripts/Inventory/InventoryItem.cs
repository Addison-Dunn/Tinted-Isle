using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class InventoryItem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Image _image;
    [SerializeField] TextMeshProUGUI _textObj;
    [SerializeField] ItemAnimations _animations;
    [Header("Other")]
    public ItemInfo Info;
    public int ReservedStacks; // when an item is dropped, it'll reserve stacks during the pickup animation
    public string ReservedItemName;

    public bool IsEmpty => Info == null;
    public bool IsFull => !Info.IsStackable || _stacks >= Info.MaxStacks;
    public int Stacks => _stacks;

    [SerializeField] int _stacks;

    private void Start()
    {
        if (!IsEmpty) // maybe put this in OnValidate
        {
            AddItem(Info, Mathf.Max(_stacks, 1));
        }
    }

    public async Task DropAndPickup()
    {
        await _animations.DropItem(1f, 0.2f);

        if (InventoryManager.Instance.CanItemFitIntoInventory(this, out InventorySlot targetSlot))
        {
            targetSlot.ReserveItemSpace(_stacks, Info.ID);
            bool sendingToHotbarSlot = InventoryManager.Instance.IsSlotAHotbarSlot(targetSlot);

            await _animations.SendToContainerLerped(targetSlot, 0.5f, sendingToHotbarSlot);

            targetSlot.ReserveItemSpace(-_stacks);
            targetSlot.AddItemToThisSlot(this);

            await _animations.SendItemToInventoryEffect(0.3f, sendingToHotbarSlot);

            Destroy(gameObject);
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

        _textObj.text = "";
        _stacks = 0;

        return removedItem;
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

    private void OnValidate()
    {
        if (!IsEmpty && _image.gameObject.activeSelf)
        {
            AddItem(Info, Mathf.Max(_stacks, 1));
        }
    }
}
