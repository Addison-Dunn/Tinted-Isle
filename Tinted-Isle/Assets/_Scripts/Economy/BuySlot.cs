using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuySlot : MonoBehaviour
{
    [SerializeField] SeedItem _item;
    [SerializeField] int _price;

    [SerializeField] TMP_Text _label;
    [SerializeField] Image _icon;
    public void SetSlot(PlantSO plantSO)
    {
        _item = new(FindAnyObjectByType<GameManager>().EmptySeedItem, plantSO, plantSO.SeedValue);

        _price = plantSO.SeedValue;
        _label.text = _price.ToString();
        _icon.enabled = true;
        _icon.sprite = plantSO.Seed;
    }

    public void NullSlot()
    {
        _item = null;
        _price = 0;
        _label.text = "";
        _icon.enabled = false;
    }

    public void BuyItem()
    {
        if(_item != null)
        {
            ShopManager.Instance.BuyItem(_item, _price, this.transform.position);
        }
    }
}
