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
            if (hoveredContainerGO.TryGetComponent<Plot>(out Plot hoveredGP))
            {
                float growthChange = 0;

                if (hoveredGP.Plant != null)
                {
                    hoveredGP.Plant.AddFlatGrowth(growthChange);
                }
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
