using UnityEngine;

public enum Moisture
{
    Desert,
    Dry,
    Normal,
    Wet,
    Marsh
}

public class Plot : MonoBehaviour
{
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Sprite covered;
    [SerializeField] Sprite desert;
    [SerializeField] Sprite dry;
    [SerializeField] Sprite normal;
    [SerializeField] Sprite wet;
    [SerializeField] Sprite marsh;

    public Moisture Moisture { get => moisture; set { moisture = value; UpdateSprite(); } }
    [SerializeField] Moisture moisture;
    public bool Purchased;
    public Vector2Int Coords => new((int)transform.position.x, (int)transform.position.y);
    public Plant Plant;

    private ButtonInventory buttonInventory;
    private GameManager gameManager;
    private PointSensor pointSensor;
    private PointAndClick pointAndClick;

    private bool hovered => pointSensor.Hovered;

    public void ChangeMoisture(int delta)
    {
        Moisture = (Moisture)Mathf.Clamp((float)Moisture + delta, 0, 4);
    }
    private void Awake()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        pointSensor = GetComponent<PointSensor>();
        buttonInventory = FindFirstObjectByType<ButtonInventory>();
        pointAndClick = FindFirstObjectByType<PointAndClick>();
    }

    private void Start()
    {
        Plant plant = GetComponentInChildren<Plant>();
        if (plant != null)
        {
            Plant = plant;
        }
    }

    private void OnEnable()
    {
        gameManager.UpdateGrowth.AddListener(WhenGrowthHappens);

        pointAndClick.onClickPush.AddListener(OnClick);
        pointAndClick.onClickRelease.AddListener(OnClickRelease);
    }

    private void OnDisable()
    {
        gameManager.UpdateGrowth.RemoveListener(WhenGrowthHappens);

        pointAndClick.onClickPush.RemoveListener(OnClick);
        pointAndClick.onClickRelease.RemoveListener(OnClickRelease);
    }

    private void Update()
    {
        pointSensor.Hoverable = !buttonInventory.open;
    }

    private void WhenGrowthHappens()
    {
        if (Plant != null)
        {
            Plant.Grow();
        }

        EffectGiver[] giverComponents = GetComponentsInChildren<EffectGiver>();
        for (int i = 0; i < giverComponents.Length; i++)
        {
            giverComponents[i].DayStarted();
        }
    }

    void OnClick()
    {
        if (hovered)
        {
            GameObject mouseObject = pointSensor.MousePosGO;
            if (mouseObject.transform.childCount != 0)
            {
                // if mouse is holding a seed, plant a flower on this plot
                ItemSeed mouseItemSeed = mouseObject.GetComponentInChildren<ItemSeed>();
                if (mouseItemSeed != null)
                {
                    Debug.Log("player was holding a seed, planting now!");
                    if (Plant.PlantSO == null)
                    {
                        /*GameObject dropFlower = Instantiate(mouseItemSeed.Prefab);
                        Plant plant = dropFlower.GetComponent<Plant>();
                        plant.SendToGardenPlot(gameObject);
                        Plant = plant;*/
                        Plant.gameObject.SetActive(true);
                        Plant.InitializePlant(mouseItemSeed.PlantSO);
                        Plant.SendToGardenPlot(gameObject, true, this);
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
                    Item itemRef = mouseObject.GetComponentInChildren<Item>();
                    if (itemRef != null)
                    {
                        #region harvest flower
                        if (itemRef.identifier == "Shears" && transform.childCount > 1) //if mouse is holding snips, harvest the flower
                        {
                            Plant.Harvest();
                            Plant.gameObject.SetActive(false);
                        }
                        #endregion

                        #region move flower
                        else if (itemRef.identifier == "Shovel")
                        {
                            ItemShovel itemShovel = mouseObject.GetComponentInChildren<ItemShovel>();
                            if (itemShovel.transform.childCount == 1 && Plant.PlantSO != null) // if the shovel isn't holding a flower
                            {
                                Debug.Log("picked up flower");
                                Plant.PickUp(this, itemShovel.gameObject);
                            }
                            else if (itemShovel.transform.childCount > 1 && Plant.PlantSO == null)// if shovel is holding a flower
                            {
                                Plant heldFlower = itemShovel.gameObject.GetComponentInChildren<Plant>();
                                Plant.gameObject.SetActive(true);
                                heldFlower.SendToGardenPlot(gameObject, false, this);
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

    private void UpdateSprite()
    {
        if (!Purchased)
        {
            spriteRenderer.sprite = covered;
            return;
        }

        spriteRenderer.sprite = Moisture switch
        {
            Moisture.Desert => desert,
            Moisture.Dry => dry,
            Moisture.Wet => wet,
            Moisture.Marsh => marsh,
            _ => normal
        };
    }

    [ContextMenu("Increase Moisture")]
    private void IncreaseMoisture()  // stupid freaking get; set; doesn't let me use the got dang inspector  >:(  so you gotta use THIS now :angry:
    {
        Moisture++;
    }

    [ContextMenu("Decrease Moisture")]
    private void DecreaseMoisture()
    {
        Moisture--;
    }
}