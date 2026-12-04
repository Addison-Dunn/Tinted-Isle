using UnityEngine;

public class ItemWater : Item
{
    [Header("water attributes")]
    public int boostLevel;

    ButtonInventory bi;
    private void Awake()
    {
        PointAndClick pnc = Object.FindAnyObjectByType<PointAndClick>();
        pnc.onClickPush.AddListener(OnClick);
        bi = Object.FindAnyObjectByType<ButtonInventory>();
    }
    void OnClick()
    {
        if (!bi.open && held && MousePosBehavior.Instance.hoveredGardenPlot != null)
        {
            GameObject hoveredContainerGO = MousePosBehavior.Instance.hoveredGardenPlot;
            hoveredContainerGO.TryGetComponent<GardenPlot>(out GardenPlot hoveredGP);
            if (hoveredGP != null)
            {
                float growthChange = 0;

                hoveredGP.growth += growthChange;
                count--;

                if (count < 1)
                {
                    Destroy(gameObject);
                }
                else
                {
                    UpdateCountText();

                }
            }
        }
    }
}
