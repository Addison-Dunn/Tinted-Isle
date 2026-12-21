using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Progress;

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
    [Header("Animation Effects")]
    [SerializeField] PlantAnimations _animations;
    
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
        homePlot = GetComponentInParent<Plot>();
        effectGivers = new List<EffectGiver>(GetComponents<EffectGiver>());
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
        int stage = Stage;
        plot.Plant.InitializePlant(plantSO);
        plot.Plant.Stage = stage;
        plot.Plant.UpdateSprite();
        if (this != plot.Plant)
        {
            NullPlot();
        }
        else if (firstTimePlaced)
        {
            StartCoroutine(plot.Plant._animations.Shake());
            StartCoroutine(plot.Plant._animations.RegressEffect());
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

        gameObject.SetActive(false);
    }

    public void Harvest()
    {
        if (Stage == 4)
        {
            int seedsAmount = Random.Range(1, maxSeeds);
            int flowersAmount = Random.Range(1, maxFlowers);

            for (int i = 0; i < flowersAmount; i++)
            {
                ItemInfo item = ScriptableObject.CreateInstance<ItemInfo>();
                item.PlantSO = PlantSO;
                item.ID = "Flower_" + PlantSO.name;
                item.Type = ItemType.Flower;
                item.AddedValue = valueAdd;
                item.Sprite = PlantSO.Flower;
                item.IsStackable = true;
                item.MaxStacks = 8;
                InventoryManager.Instance.DropItemForPickup(item, transform.position);
            }

            for (int i = 0; i < seedsAmount; i++)
            {
                ItemInfo item = ScriptableObject.CreateInstance<ItemInfo>();
                item.PlantSO = PlantSO;
                item.ID = "Seed_" + PlantSO.name;
                item.Type = ItemType.Seed;
                item.AddedValue = valueAdd;
                item.Sprite = PlantSO.Seed;
                item.IsStackable = true;
                item.MaxStacks = 16;
                InventoryManager.Instance.DropItemForPickup(item, transform.position);
            }
        }
        NullPlot();
    }

    public void PickUp(Plot plot, Transform parentTarget)
    {
        homePlot = plot;
        transform.parent = parentTarget;
        transform.localPosition = Vector3.zero;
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
            StartCoroutine(_animations.GrowEffect());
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
        effectGivers = new List<EffectGiver>(GetComponents<EffectGiver>());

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
        maxSeeds = PlantSO.MaxSeeds;
        maxFlowers = PlantSO.MaxFlowers;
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
            2 => PlantSO.Stage2,
            3 => PlantSO.Stage3,
            4 => PlantSO.Stage4,
            _ => PlantSO.Stage1
        };
    }
}
