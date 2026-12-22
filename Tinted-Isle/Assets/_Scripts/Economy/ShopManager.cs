using System;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [Tooltip("The number of slots the shop has for stock")]
    [SerializeField] int shopSize;
    [Tooltip("Plants in the shop today")]
    public List<PlantSO> PlantsForSale;
    [Tooltip("Plants that can appear in the shop")]
    public List<PlantSO> SellPool;

    public void SetUpShop()
    {
        PlantsForSale.Clear();
        for(int i = 0;  i < shopSize; i++)
        {
            int rdx = UnityEngine.Random.Range(0, SellPool.Count-1);
            PlantsForSale.Add(SellPool[rdx]);
            SellPool.RemoveAt(rdx);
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
