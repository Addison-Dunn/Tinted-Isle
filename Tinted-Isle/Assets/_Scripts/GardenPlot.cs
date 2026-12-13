using UnityEngine;
using UnityEngine.Diagnostics;
using UnityEngine.InputSystem;

public enum GardenPlotLevel { marsh, wet, normal, dry, desert}
public class GardenPlot : MonoBehaviour
{
    public SpriteRenderer sr;

    public Sprite covered;
    public Sprite normal;
    public Sprite dry1;
    public Sprite dry2;
    public Sprite wet1;
    public Sprite wet2;

    public GardenPlotLevel gplevel = GardenPlotLevel.normal;
    public ButtonInventory bi;
    public float growth;
    public bool hovered => ps.Hovered;

    [SerializeField] Plant plant;

    private InputAction clickAction;
    private PointSensor ps;
    private PointAndClick pnc;
    private GameManager gm;


    private void Awake()
    {
        gm = Object.FindAnyObjectByType<GameManager>();
        
        ps = GetComponent<PointSensor>();
        pnc = ps.MousePosGO.transform.GetComponentInParent<PointAndClick>();
    }

    private void OnEnable()
    {
        gm.UpdateGrowth.AddListener(UpdateContainedFlowerGrowth);

        pnc.onClickPush.AddListener(OnClick);
        pnc.onClickRelease.AddListener(OnClickRelease);
    }

    private void OnDisable()
    {
        gm.UpdateGrowth.RemoveListener(UpdateContainedFlowerGrowth);

        pnc.onClickPush.RemoveListener(OnClick);
        pnc.onClickRelease.RemoveListener(OnClickRelease);
    }

    private void Update()
    {
        if (bi.open)
        {
            ps.Hoverable = false;
        }
        else
        {
            ps.Hoverable = true;
        }
    }

    void OnClick()
    {
        if (hovered)
        {
            if (ps.MousePosGO.transform.childCount != 0)
            {
                // if mouse is holding a seed, plant a flower on this plot
                ItemSeed mouseItemSeed = ps.MousePosGO.GetComponentInChildren<ItemSeed>();
                if (mouseItemSeed != null)
                {
                    if (gameObject.transform.childCount == 1)
                    {
                        GameObject dropFlower = Instantiate(mouseItemSeed.Prefab);
                        FlowerPlanted fp = dropFlower.GetComponent<FlowerPlanted>();
                        fp.SendToGardenPlot(gameObject);
                        mouseItemSeed.count--;
                        mouseItemSeed.UpdateCountText();

                        if (mouseItemSeed.count == 0)
                        {
                            Destroy(mouseItemSeed.gameObject);
                        }
                    }
                    else
                    {
                        mouseItemSeed.SendToContainer(mouseItemSeed.lastContainer);
                    }
                }
                else // if mouse isnt holding a seed...
                {
                    Item itemRef = ps.MousePosGO.GetComponentInChildren<Item>();
                    if (itemRef != null)
                    {
                        FlowerPlanted fp = GetComponentInChildren<FlowerPlanted>();
                        #region harvest flower
                        if (itemRef.identifier == "Shears" && transform.childCount > 1) //if mouse is holding snips, harvest the flower
                        {
                            fp.Harvest();
                        }
                        #endregion

                        #region move flower
                        else if (itemRef.identifier == "Shovel") 
                        {
                            ItemShovel itemShovel = ps.MousePosGO.GetComponentInChildren<ItemShovel>();
                            if (itemShovel.transform.childCount == 1 && transform.childCount > 1) // if the shovel isn't holding a flower
                            {
                                Debug.Log("picked up flower");
                                fp.PickUp(this, itemShovel.gameObject);
                            }
                            else if (itemShovel.transform.childCount > 1 && transform.childCount == 1)// if shovel is holding a flower
                            {
                                FlowerPlanted heldFlower = itemShovel.gameObject.GetComponentInChildren<FlowerPlanted>();
                                heldFlower.SendToGardenPlot(gameObject);
                            }
                        }
                        #endregion
                    }
                }
            }
        }
    }
    void OnClickRelease()
    {
        
    }

    void UpdateContainedFlowerGrowth()
    {
        if (plant != null)
        {
            plant.Grow();
        }

        /*if(transform.childCount > 1)
        {
            FlowerPlanted fp = GetComponentInChildren<FlowerPlanted>();
            int plantGrowthDelta = 0;

            #region determine how to clamp growth based on the contained plant's attributes
            float clampedGrowth = 0;
            clampedGrowth = Mathf.Clamp(growth, fp.minGrowthChance, fp.maxGrowthChance);

            #endregion

            #region determine how much the containd plant will grow
            if (clampedGrowth < 0)
            {
                plantGrowthDelta = Random.value <= Mathf.Abs(clampedGrowth) ? -1 : 0;
            }
            else if (clampedGrowth < 0.5f)
            {
                plantGrowthDelta = 0;
            }
            else if (clampedGrowth < 1)
            {
                plantGrowthDelta = Random.value <= clampedGrowth ? 1 : 0;
            }
            else if (clampedGrowth < 2)
            {
                plantGrowthDelta = Random.value <= Utils.Map(clampedGrowth,-1,2,0,1,true) ? 2 : 1;
            }
            else if (clampedGrowth == 2)
            {
                plantGrowthDelta = 2;
            }
            fp.InitializeGrowth(plantGrowthDelta);
            #endregion
        }*/
    }

}
