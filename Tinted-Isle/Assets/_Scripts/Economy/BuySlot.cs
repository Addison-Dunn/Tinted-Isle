using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuySlot : MonoBehaviour
{
    [SerializeField] ItemInfo item;
    [SerializeField] int price;

    [SerializeField] TMP_Text label;
    [SerializeField] Image icon;
    public void SetSlot(PlantSO plantSO)
    {
        item = Instantiate(FindFirstObjectByType<GameManager>().EmptySeedItem);
        if (item != null)
        {
            item.PlantSO = plantSO;
            item.ID += plantSO.name;
            item.name = "Seed_" + plantSO.name;
            item.Sprite = plantSO.Seed;
            price = plantSO.SeedValue;
            label.text = price.ToString();
            icon.enabled = true;
            icon.sprite = plantSO.Seed;
        }
    }

    public void NullSlot()
    {
        item = null;
        price = 0;
        label.text = "";
        icon.enabled = false;
    }

    public void BuyItem()
    {
        if(item != null)
        {
            ShopManager.Instance.BuyItem(item, price, this.transform.position);
        }
    }
}
