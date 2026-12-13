using UnityEngine;

public enum Color
{
    Red,
    Orange,
    Yellow,
    Green,
    Blue,
    Indigo,
    Violet,
    Pink,
    Brown
}

public class Plant : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] Sprite stage1;
    [SerializeField] Sprite stage2;
    [SerializeField] Sprite stage3;
    [SerializeField] Sprite stage4;
    [Header("Renderer")]
    [SerializeField] SpriteRenderer spriteRenderer;
    [Header("harvest")]
    [SerializeField] GameObject seedItemPrefab;
    [SerializeField] GameObject plantItemPrefab;
    [SerializeField] int maxSeeds;
    [SerializeField] int maxFlowers;

    public Color Color;
    public float MaxGrowth = 2;
    public float Growth = 1;
    public int Value;
    public int Stage = 1;
    public int ChainConnections;
    public bool CapMaxMoves;
    public int MaxMoves = 3;

    private int timesMoved;
    private float growthAdd;
    private int valueAdd;

    private Plot lastPlot;

    public void SendToGardenPlot(GameObject targetContainer)
    {
        transform.parent = targetContainer.transform;
        transform.localPosition = Vector2.zero;
    }

    public void Harvest()
    {
        if (Stage == 4)
        {
            int seedsAmount = Random.Range(1, maxSeeds);
            int flowersAmount = Random.Range(1, maxFlowers);

            //drop flowers
            for (int i = 0; i < flowersAmount; i++)
            {
                GameObject droppedFlower = Instantiate(plantItemPrefab, transform.position, Quaternion.identity);
                Item item = droppedFlower.GetComponent<Item>();
                item.droppedItem = true;
            }

            //drop seeds
            for (int i = 0; i < seedsAmount; i++)
            {
                GameObject droppedSeed = Instantiate(seedItemPrefab, transform.position, Quaternion.identity);
                Item item = droppedSeed.GetComponent<Item>();
                item.droppedItem = true;
            }
        }

        Destroy(gameObject);
    }

    public void PickUp(Plot lastPlot, GameObject parentTarget)
    {
        this.lastPlot = lastPlot;
        transform.parent = parentTarget.transform;
        transform.localPosition = new Vector3(-0.25f, -0.25f, -0.25f);
    }

    public float GetEffectiveGrowth()
    {
        return Growth + growthAdd;
    }

    public void AddFlatGrowth(float addGrowth)
    {
        growthAdd += addGrowth;
    }

    public void AddFlatValue(int addvalue)
    {
        valueAdd += addvalue;
    }

    public void Grow()
    {
        DetermineGrowth();
        UpdateSprite();
    }

    private protected virtual void DetermineGrowth()
    {
        int plantGrowthDelta = 0;

        float clampedGrowth = Mathf.Clamp(Growth + growthAdd, 0f, 2f);

        if (clampedGrowth <= 1f)
        {
            plantGrowthDelta = Random.value <= clampedGrowth ? 1 : 0;
        }
        else if (clampedGrowth <= 2)
        {
            plantGrowthDelta = Random.value + 1 <= clampedGrowth ? 2 : 1;
        }

        Stage = Mathf.Clamp(Stage + plantGrowthDelta, 1, 4);
    }

    private void UpdateSprite()
    {
        spriteRenderer.sprite = Stage switch
        {
            2 => stage2,
            3 => stage3,
            4 => stage4,
            _ => stage1
        };
    }
}
