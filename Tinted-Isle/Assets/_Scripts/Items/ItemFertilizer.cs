using UnityEngine;

public class ItemFertilizer : Item
{
    [Header("fertilizer attributes")]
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
            if(hoveredContainerGO.TryGetComponent<Plot>(out Plot hoveredGP))
            {
                float growthChange = 0;

                #region determine growth change based on wetness/dryness of the plot
                switch (hoveredGP.Moisture)
                {
                    case (Moisture.Marsh):
                        break;
                    case (Moisture.Wet):
                        growthChange = 0.125f;
                        break;
                    case (Moisture.Dry):
                        growthChange = 0.25f;

                        break;
                    case (Moisture.Desert):
                        growthChange = 0.75f;
                        break;
                    default:
                        growthChange = 0.25f;
                        break;
                }
                #endregion

                if (hoveredGP.Plant != null)
                {
                    hoveredGP.Plant.AddFlatGrowth(growthChange);
                }
                count--;

                if(count < 1)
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
