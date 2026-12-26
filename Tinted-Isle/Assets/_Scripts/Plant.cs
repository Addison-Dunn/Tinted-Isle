using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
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

    public int Tier => _tier;
    public int ChainConnections => _chainConnections;
    public List<PlantColor> Colors => _colors;

    [Header("Renderer")]
    [SerializeField] SpriteRenderer _spriteRenderer;
    [Header("Animation Effects")]
    [SerializeField] PlantAnimations _animations;

    public bool QueueForRegression;
    public Action OnGrowth;
    public Action OnBeforeGrowth;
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
    [SerializeField] float _growthAdd;
    private int _valueAdd;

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

        StartCoroutine(_animations.Shake());
        StartCoroutine(_animations.RegressEffect());

        OnPlacement?.Invoke();
    }

    public void MovePlantToPlot(Plot plot)
    {
        if (_homePlot == plot)
        {
            transform.parent = _homePlot.transform;
            transform.localPosition = Vector3.zero;
            return;
        }

        plot.Plant.CopyValuesTo(plantToCopy: this);
        plot.Plant.InitializeEffectGivers();
        plot.Plant.CopyStatusesTo(_homePlot.Statuses.GetEffectComponents());
        plot.Plant.UpdateSprite();
        plot.Plant.OnMovement?.Invoke();
        
        if (this != plot.Plant) // we should make it if a player picks up a plant just to put it back to its original spot, it'll just count as a cancelled move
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
        transform.parent = _homePlot.transform;
        transform.localPosition = Vector3.zero;
        PlantSO = null;
        _stage = 0;
        _colors.Clear();
        _spriteRenderer.sprite = null;

        EffectGiver[] giverComponents = GetComponents<EffectGiver>();
        for (int i = 0; i < giverComponents.Length; i++)
        {
            giverComponents[i].DisableEffectGiver();
        }

        gameObject.SetActive(false);
    }

    public void Harvest()
    {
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

            for (int i = 0; i < seedsAmount; i++)
            {
                ItemInfo item = Instantiate(FindFirstObjectByType<GameManager>().EmptySeedItem);
                item.PlantSO = PlantSO;
                item.ID += PlantSO.name;
                item.AddedValue = valueAdd;
                item.Sprite = PlantSO.Seed;
                InventoryManager.Instance.DropItemForPickup(item, transform.position);
            }
        }
        NullPlot();
    }

    public void PickUp(Plot plot, Transform parentTarget)
    {
        transform.parent = parentTarget;
        transform.localPosition = Vector3.zero;
    }

    public float GetEffectiveGrowth() => _growth + _growthAdd;

    public void ChangeFlatGrowth(float changeGrowth)
    {
        _growthAdd += changeGrowth;
    }

    public void ChangeFlatValue(int changeValue)
    {
        _valueAdd += changeValue;
    }

    public void Grow()
    {
        OnBeforeGrowth?.Invoke();
        if (QueueForRegression)
        {
            QueueForRegression = false;
            _stage = Mathf.Clamp(_stage - 1, 1, 4);
            UpdateSprite();
            StartCoroutine(_animations.RegressEffect());
            return;
        }

        if (PlantSO != null)
        {
            DetermineGrowth();
            UpdateSprite();
            StartCoroutine(_animations.GrowEffect());
        }
        OnGrowth?.Invoke();
    }

    public void Harvest()
    {
        OnHarvest?.Invoke();
        if (_stage == 4)
        {
            int seedsAmount = Random.Range(1, _maxSeeds);
            int flowersAmount = Random.Range(1, _maxFlowers);

            DropItem(PlantSO.SeedItemInfo, seedsAmount);
            DropItem(PlantSO.FlowerItemInfo, flowersAmount);
        }
        NullPlot();

        void DropItem(ItemInfo item, int count) // the rare local method... I gotta take a picture of this...
        {
            for (int i = 0; i < count; i++)
            {
                InventoryManager.Instance.DropItemForPickup(item, transform.position);
            }
        }
    }

    public void DestroyPlant()
    {
        NullPlot();
        // Could add a visual effect here for plant being destroyed
    }

    private void Awake()
    {
        _homePlot = GetComponentInParent<Plot>();
        _giverComponents = new List<EffectGiverComponent>(GetComponents<EffectGiverComponent>());
    }

    private void Start()
    {
        FindFirstObjectByType<GameManager>().UpdateGrowth.AddListener(Grow);
    }

    private void ResetValues()
    {
        _stage = 1;
        _chainConnections = 0;
        QueueForRegression = false;
    }

    private void CopyStatusesTo(EffectComponent[] statusesToCopy)
    {
        for (int i = 0; i < statusesToCopy.Length; i++)
        {
            EffectComponent status = statusesToCopy[i];
            if (status.FollowPlant)
            {
                _homePlot.Statuses.AddCopiedStatus(status);
                status.RemoveEffect();
            }
        }
    }

    private void CopyValuesTo(Plant plantToCopy)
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
        _growthAdd = plantToCopy._growthAdd; // copying these over might not be correct. we'll find out, won't we?
        _valueAdd = plantToCopy._valueAdd;
    }

    private void DetermineGrowth()
    {
        int plantGrowthDelta = 0;

        float clampedGrowth = Mathf.Clamp(GetEffectiveGrowth(), 0f, 2f);

        if (clampedGrowth <= 1f)
        {
            plantGrowthDelta = Random.value <= clampedGrowth ? 1 : 0;
        }
        else if (clampedGrowth <= 2)
        {
            plantGrowthDelta = Random.value + 1 <= clampedGrowth ? 2 : 1;
        }

        _stage = Mathf.Clamp(_stage + plantGrowthDelta, 1, 4);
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
