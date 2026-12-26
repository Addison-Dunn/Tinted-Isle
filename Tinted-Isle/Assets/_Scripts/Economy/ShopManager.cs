using System;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance;
    [Tooltip("Plants in the shop today")]
    public List<PlantSO> PlantsForSale; //public so it can be read by other things
    [Tooltip("Plants that can appear in the shop")] //public so it can be added to for progression
    public List<PlantSO> SellPool;
    [Tooltip("Shop inventory slots")]
    [SerializeField] List<BuySlot> buySlots;
    [Tooltip("Sell slot grid container")]
    [SerializeField] GameObject sellGrid;
    [Tooltip("List of sell slots (auto-populated at start)")]
    [SerializeField] List<SellSlot> sellSlots;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(this);
        }
    }
    private void Start()
    {
        FindFirstObjectByType<GameManager>().UpdateGrowth.AddListener(SetUpShop);

        sellSlots = new List<SellSlot>(sellGrid.GetComponentsInChildren<SellSlot>());
    }


    public void SetUpShop()
    {
        PlantsForSale.Clear();
        for(int i = 0;  i < buySlots.Count; i++)
        {
            if(SellPool.Count < 1)
            {
                buySlots[i].NullSlot();
                continue;
            }
            int rdx = UnityEngine.Random.Range(0, SellPool.Count-1);
            PlantsForSale.Add(SellPool[rdx]);
            SellPool.RemoveAt(rdx);
            buySlots[i].SetSlot(PlantsForSale[i]);
        }
        SellPool.AddRange(PlantsForSale);

    }

    public void SellItems()
    {
        foreach(SellSlot sellSlot in sellSlots)
        {
            if(sellSlot.GetItem().Info != null)
            {
                SellItem(sellSlot.GetItem());
            }
        }
    }

    public void SellItem(InventoryItem item)
    {
        int sellValue = item.Info.AddedValue + item.Info.PlantSO.Value;
        if(item.Info.Type == ItemType.Seed)
        {
            sellValue = (int)Math.Round(sellValue * 0.5f);
        }
        sellValue *= item.Stacks;
        Player.Instance.Money += sellValue;
        item.RemoveStack(item.Stacks);
    }

    public void BuyItem(ItemInfo item, int price, Vector3 slotPosition)
    {
        if(Player.Instance.Money < price)
        {
            Debug.Log("Player did not have enough money to buy this");
            return;
        }
        Player.Instance.Money -= price;
        InventoryManager.Instance.DropItemForPickup(item, slotPosition);
    }
}
