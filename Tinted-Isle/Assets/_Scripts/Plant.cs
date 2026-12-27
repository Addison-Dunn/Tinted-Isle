using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;
using Random = UnityEngine.Random;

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
    public PlantMoving MoveComponent;
    public PlantStatsHandler StatsComponent;
    public PlantSO PlantSO;

    public int Tier => _tier;
    public int ChainConnections => _chainConnections;
    public List<PlantColor> Colors => _colors;
    public float BaseGrowth => _growth;
    public int BaseValue => _value;

    [Header("Renderer")]
    [SerializeField] SpriteRenderer _spriteRenderer;
    [Header("Animation Effects")]
    [SerializeField] PlantAnimations _animations;

    public bool QueueForRegression;
    public Action OnTryToGrow;
    public Action OnBeforeTryToGrow;
    public Action OnGrowth;
    public Action OnRegression;
    public Action OnMovement;
    public Action OnPlacement;
    public Action OnHarvest;

    private List<PlantColor> _colors = new();
    private int _maxSeeds;
    private int _maxFlowers;
    private float _maxGrowth;
    [SerializeField] float _growth;
    private int _value;
    private int _stage = 1;
    private int _chainConnections;
    private int _tier;

    private Plot _homePlot;
    [SerializeField] List<EffectGiverComponent> _giverComponents;

    public void GiveNewSOWithoutResettingValues(PlantSO plantSO)
    {
        PlantSO = plantSO;
        LoadSOBaseStats();
        InitializeEffectGivers();
        UpdateSprite();
    }

    public void PlantCrop(PlantSO plantSO)
    {
        PlantSO = plantSO;
        LoadSOBaseStats();
        ResetValues();
        InitializeEffectGivers();
        UpdateSprite();

        OnPlacement?.Invoke();
    }

    public void TryToGrow()
    {
        if (PlantSO == null)
        {
            return;
        }

        OnBeforeTryToGrow?.Invoke();

        if (StatsComponent.Regression(ref QueueForRegression))
        {
            OnRegression?.Invoke();
            _stage--;
        }
        else if (StatsComponent.Growth(out int stageIncrease))
        {
            OnGrowth?.Invoke();
            _stage = Mathf.Clamp(_stage + stageIncrease, 1, 4);
        }
        UpdateSprite();

        OnTryToGrow?.Invoke();
    }

    public void Harvest()
    {
        OnHarvest?.Invoke();
        if (_stage == 4)
        {
            int seedsAmount = Random.Range(1, _maxSeeds);
            int flowersAmount = Random.Range(1, _maxFlowers);

            for (int i = 0; i < flowersAmount; i++)
            {
                ItemInfo item = Instantiate(FindFirstObjectByType<GameManager>().EmptyFlowerItem);
                item.PlantSO = PlantSO;
                item.ID += PlantSO.name;
                item.AddedValue = valueAdd;
                item.Sprite = PlantSO.Flower;
                InventoryManager.Instance.DropItemForPickup(item, transform.position);
            }
            DropItem(PlantSO.SeedItemInfo, seedsAmount);
            DropItem(PlantSO.FlowerItemInfo, flowersAmount);
        }
        NullPlant();

        void DropItem(ItemInfo item, int count) // the rare local method... I gotta take a picture of this...
        {
            for (int i = 0; i < count; i++)
            {
                ItemInfo item = Instantiate(FindFirstObjectByType<GameManager>().EmptySeedItem);
                item.PlantSO = PlantSO;
                item.ID += PlantSO.name;
                item.AddedValue = valueAdd;
                item.Sprite = PlantSO.Seed;
                InventoryManager.Instance.DropItemForPickup(item, transform.position);
            }
        }
    }

    public void DestroyPlant()
    {
        NullPlant();
        // Could add a visual effect here for plant being destroyed
    }

    public void CopyPlant(Plant plantToCopy)
    {
        PlantSO = plantToCopy.PlantSO;
        _colors = new(plantToCopy.Colors);
        _maxSeeds = plantToCopy._maxSeeds;
        _maxFlowers = plantToCopy._maxFlowers;
        _maxGrowth = plantToCopy._maxGrowth;
        _growth = plantToCopy._growth;
        _value = plantToCopy._value;
        _stage = plantToCopy._stage;
        _chainConnections = plantToCopy._chainConnections;
        _tier = plantToCopy._tier;
        StatsComponent.CopyBenefits(plantToCopy);

        InitializeEffectGivers();
        UpdateSprite();
    }

    public void NullPlant()
    {
        transform.parent = _homePlot.transform;
        transform.localPosition = Vector3.zero;
        PlantSO = null;
        _homePlot.HasPlant = false;
        _stage = 0;
        _colors.Clear();
        _spriteRenderer.sprite = null;

        EffectGiverComponent[] giverComponents = GetComponents<EffectGiverComponent>();
        for (int i = 0; i < giverComponents.Length; i++)
        {
            Destroy(giverComponents[i]);
        }

        gameObject.SetActive(false);
    }

    private void Awake()
    {
        _homePlot = GetComponentInParent<Plot>();
        _giverComponents = new List<EffectGiverComponent>(GetComponents<EffectGiverComponent>());
    }

    private void OnEnable()
    {
        _animations.Initialize();
    }

    private void OnDisable()
    {
        _animations.Disable();
    }

    private void Start()
    {
        FindFirstObjectByType<GameManager>().UpdateGrowth.AddListener(TryToGrow);
    }

    private void ResetValues()
    {
        _stage = 1;
        _chainConnections = 0;
        QueueForRegression = false;
    }

    

    private void InitializeEffectGivers()
    {
        _giverComponents = new List<EffectGiverComponent>(GetComponents<EffectGiverComponent>());

        for (int i = 0; i < PlantSO.EffectList.Count; i++)
        {
            EffectDefinition effectDef = PlantSO.EffectList[i];
            _giverComponents.Add(gameObject.AddComponent<EffectGiverComponent>().Initialize(effectDef, _homePlot));
        }
    }

    private void LoadSOBaseStats()
    {
        _maxSeeds = PlantSO.MaxSeeds;
        _maxFlowers = PlantSO.MaxFlowers;
        _colors.Clear();
        _colors.AddRange(PlantSO.Colors);
        _maxGrowth = PlantSO.MaxGrowth;
        _growth = PlantSO.Growth;
        _value = PlantSO.Value;
        _tier = PlantSO.Tier;
    }

    private void UpdateSprite()
    {
        _spriteRenderer.sprite = _stage switch
        {
            2 => PlantSO.Stage2,
            3 => PlantSO.Stage3,
            4 => PlantSO.Stage4,
            _ => PlantSO.Stage1
        };
    }
}
