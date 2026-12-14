using System.Collections;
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
    [Header("Grow Effect")]
    public float growEffectTime;
    private AnimationCurve growEffectEasing;
    private AnimationCurve growShakeEasing;
    private AnimationCurve regressEffectEasing;
    public float growShakeMag;
    public float growShakeDur;

    public Color Color;
    public float MaxGrowth = 2;
    public float Growth = 1;
    public int Value;
    public int Stage = 1;
    public int Tier;
    public int ChainConnections;
    public bool CapMaxMoves;
    public int MaxMoves = 3;

    private int timesMoved;
    private float growthAdd;
    private int valueAdd;

    private Plot lastPlot;

    private void Awake()
    {
        Library library = FindFirstObjectByType<Library>();
        growEffectEasing = library.flowerGrow;
        growShakeEasing = library.flowerPlaceShake;
        regressEffectEasing = library.flowerRegress;
}

    public void SendToGardenPlot(GameObject targetContainer, bool firstTimePlaced, Plot plot)
    {
        transform.parent = targetContainer.transform;
        transform.localPosition = Vector2.zero;
        StartCoroutine(Shake(growShakeDur, growShakeMag));
        StartCoroutine(RegressEffect());

        if (firstTimePlaced)
        {
            EffectGiver[] giverComponents = GetComponents<EffectGiver>();
            for (int i = 0; i < giverComponents.Length; i++)
            {
                giverComponents[i].PlantPlaced(plot);
            }
        }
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
                item.StartCoroutine(item.DropItem(1, 0.2f));
            }

            //drop seeds
            for (int i = 0; i < seedsAmount; i++)
            {
                GameObject droppedSeed = Instantiate(seedItemPrefab, transform.position, Quaternion.identity);
                Item item = droppedSeed.GetComponent<Item>();
                item.droppedItem = true;
                item.StartCoroutine(item.DropItem(1, 0.2f));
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
        StartCoroutine(GrowEffect());
    }

    private void DetermineGrowth()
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

    public IEnumerator GrowEffect()
    {
        Vector3 scale = new Vector3(1.5f, 1.5f, 1.5f);
        float elapsed = 0;
        while (elapsed < growEffectTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / growEffectTime;
            t = growEffectEasing.Evaluate(t);
            transform.localScale = new Vector3(t, t, t);
            //transform.localScale = Vector3.Lerp(scale, new Vector3(1, 1, 1), t);
            yield return null;
        }
    }

    public IEnumerator RegressEffect()
    {
        Vector3 scale = new Vector3(1.5f, 1.5f, 1.5f);
        float elapsed = 0;
        while (elapsed < growEffectTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / growEffectTime;
            t = regressEffectEasing.Evaluate(t);
            transform.localScale = new Vector3(t, t, t);
            //transform.localScale = Vector3.Lerp(scale, new Vector3(1, 1, 1), t);
            yield return null;
        }
    }

    public IEnumerator Shake(float duration, float magnitude)
    {
        float elapsed = 0;
        Vector3 originalLocalPos = transform.localPosition;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            Vector2 randomOffset = Random.insideUnitCircle * (magnitude * growShakeEasing.Evaluate(t));

            Vector3 randomPos = new Vector3(randomOffset.x + originalLocalPos.x, randomOffset.y + originalLocalPos.y, originalLocalPos.z);
            transform.localPosition = randomPos;

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalLocalPos;
    }
}
