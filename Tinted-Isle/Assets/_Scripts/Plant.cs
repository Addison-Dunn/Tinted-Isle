using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum PlantColor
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
    public PlantSO PlantSO;
    [Header("Renderer")]
    [SerializeField] SpriteRenderer spriteRenderer;
    [Header("Harvest")]
    [SerializeField] int maxSeeds;
    [SerializeField] int maxFlowers;
    [Header("Grow Effect")]
    public float growEffectTime;
    private AnimationCurve growEffectEasing;
    private AnimationCurve growShakeEasing;
    private AnimationCurve regressEffectEasing;
    public float growShakeMag;
    public float growShakeDur;

    public List<PlantColor> Colors;
    public float MaxGrowth;
    public float Growth;
    public int Value;
    public int Stage = 1;
    public int Tier;
    public int ChainConnections;
    [DoNotSerialize] public bool CapMaxMoves;
    public int MaxMoves;

    private int timesMoved;
    private float growthAdd;
    private int valueAdd;

    [SerializeField] Plot homePlot;
    [SerializeField] List<EffectGiver> effectGivers;
    private void Awake()
    {
        Library library = FindFirstObjectByType<Library>();
        growEffectEasing = library.flowerGrow;
        growShakeEasing = library.flowerPlaceShake;
        regressEffectEasing = library.flowerRegress;
        effectGivers = new List<EffectGiver>(GetComponents<EffectGiver>());
        homePlot = GetComponentInParent<Plot>();
    }

    public void GiveNewSOWithoutResettingValues(PlantSO plantSO)
    {
        PlantSO = plantSO;
        LoadSOBaseStats();
        InitializeEffectGivers();
        UpdateSprite();
    }

    public void SendToGardenPlot(GameObject targetContainer, bool firstTimePlaced, Plot plot, PlantSO plantSO)
    {
        plot.Plant.InitializePlant(plantSO);
        plot.Plant.Stage = Stage;
        plot.Plant.UpdateSprite();
        if (this != plot.Plant)
        {
            NullPlot();
        }
        else
        {
            StartCoroutine(plot.Plant.Shake(growShakeDur, growShakeMag));
            StartCoroutine(plot.Plant.RegressEffect());
        }
        
        EffectGiver[] giverComponents = plot.Plant.GetComponents<EffectGiver>();
        for (int i = 0; i < giverComponents.Length; i++)
        {
            if (firstTimePlaced)
            {
                giverComponents[i].PlantPlaced(plot);
            }
            else
            {
                giverComponents[i].PlantMoved(plot);
            }
        }
    }

    public void NullPlot()
    {
        transform.parent = homePlot.transform;
        transform.localPosition = Vector3.zero;
        PlantSO = null;
        Stage = 0;
        spriteRenderer.sprite = null;

        EffectGiver[] giverComponents = GetComponents<EffectGiver>();
        for (int i = 0; i < giverComponents.Length; i++)
        {
            giverComponents[i].DisableEffectGiver();
        }

        this.gameObject.SetActive(false);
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
                InventoryManager.Instance.DropItemForPickup(PlantSO.FlowerItemInfo, transform.position);

                /*GameObject droppedFlower = Instantiate(PlantSO.plantItemPrefab, transform.position, Quaternion.identity);
                Item item = droppedFlower.GetComponent<Item>();
                item.droppedItem = true;
                item.StartCoroutine(item.DropItem(1, 0.2f));*/
            }

            //drop seeds
            for (int i = 0; i < seedsAmount; i++)
            {
                InventoryManager.Instance.DropItemForPickup(PlantSO.SeedItemInfo, transform.position);

                /*GameObject droppedSeed = Instantiate(PlantSO.seedItemPrefab, transform.position, Quaternion.identity);
                Item item = droppedSeed.GetComponent<Item>();
                item.droppedItem = true;
                item.StartCoroutine(item.DropItem(1, 0.2f));*/
            }
        }
        NullPlot();
    }

    public void PickUp(Plot plot, GameObject parentTarget)
    {
        homePlot = plot;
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
        if (PlantSO != null)
        {
            DetermineGrowth();
            UpdateSprite();
            StartCoroutine(GrowEffect());
        }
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

    private void InitializePlant(PlantSO plantSO)
    {
        transform.parent = homePlot.transform;
        transform.localPosition = Vector3.zero;

        PlantSO = plantSO;
        //Loading stats from ScriptableObject
        LoadSOBaseStats();
        InitializeEffectGivers();

        //Reset per-plant stats
        ResetStats();

        UpdateSprite();
    }

    private void InitializeEffectGivers()
    {
        effectGivers = new List<EffectGiver>(GetComponents<EffectGiver>()); //ensures the effectGivers list is accurate. currently redundant

        int effectGiversDifference = (effectGivers.Count - PlantSO.EffectList.Count);
        if (effectGiversDifference > 0)
        {
            for (int i = 0; i < effectGiversDifference; i++)
            {
                Destroy(effectGivers[^1]);
                effectGivers.RemoveAt(effectGivers.Count - 1);
            }
        }
        if (effectGiversDifference < 0)
        {
            for (int i = 0; i < Mathf.Abs(effectGiversDifference); i++)
            {
                EffectGiver newGiver = this.gameObject.AddComponent<EffectGiver>();
                effectGivers.Add(newGiver);
            }
        }

        for (int i = 0; i < effectGivers.Count; i++)
        {
            effectGivers[i].EffectDef = PlantSO.EffectList[i];
        }
    }

    private void LoadSOBaseStats()
    {
        maxSeeds = PlantSO.maxSeeds;
        maxFlowers = PlantSO.maxFlowers;
        Colors = PlantSO.Colors;
        MaxGrowth = PlantSO.MaxGrowth;
        Growth = PlantSO.Growth;
        Value = PlantSO.Value;
        Tier = PlantSO.Tier;
        CapMaxMoves = PlantSO.CapMaxMoves;
        MaxMoves = PlantSO.MaxMoves;
    }

    private void ResetStats()
    {
        ChainConnections = 0;
        timesMoved = 0;
        growthAdd = 0;
        valueAdd = 0;
        Stage = 1;
    }

    private void UpdateSprite()
    {
        spriteRenderer.sprite = Stage switch
        {
            2 => PlantSO.stage2,
            3 => PlantSO.stage3,
            4 => PlantSO.stage4,
            _ => PlantSO.stage1
        };
    }

    private IEnumerator GrowEffect()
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

    private IEnumerator RegressEffect()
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

    private IEnumerator Shake(float duration, float magnitude)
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
