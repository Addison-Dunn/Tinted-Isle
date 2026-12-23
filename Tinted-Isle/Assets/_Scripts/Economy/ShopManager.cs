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
    }
    public void SetUpShop()
    {
        PlantsForSale.Clear();
        for(int i = 0;  i < buySlots.Count; i++)
        {
            int rdx = UnityEngine.Random.Range(0, SellPool.Count-1);
            PlantsForSale.Add(SellPool[rdx]);
            SellPool.RemoveAt(rdx);
            buySlots[i].SetSlot(PlantsForSale[i]);
        }
        SellPool.AddRange(PlantsForSale);

    }

    public void SellItem(InventoryItem item, int quantity)
    {
        int sellValue = item.Info.AddedValue + item.Info.PlantSO.Value;
        if(item.Info.Type == ItemType.Seed)
        {
            sellValue = (int)Math.Round(sellValue * 0.5f);
        }
        sellValue *= quantity;
        Player.Instance.Money += sellValue;
        item.RemoveStack(quantity);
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
