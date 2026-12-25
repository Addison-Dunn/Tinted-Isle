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

public class Plant : Effectable
{
    public PlantSO PlantSO;

    public int Tier => _tier;
    public int ChainConnections => _chainConnections;
    public List<PlantColor> Colors => _colors;

    [Header("Renderer")]
    [SerializeField] SpriteRenderer _spriteRenderer;
    [Header("Animation Effects")]
    [SerializeField] PlantAnimations _animations;
    [Space]
    [SerializeField] GameObject _effectsContainer;
    [SerializeField] GameObject _statusesContainer;

    public bool QueueForRegression;
    public Action OnGrowth;
    public Action OnMovement;
    public Action OnPlacement;

    private List<PlantColor> _colors = new();
    private int _maxSeeds;
    private int _maxFlowers;
    private float _maxGrowth;
    private float _growth;
    private int _value;
    private int _stage = 1;
    private int _chainConnections;
    private int _tier;
    private float _growthAdd;
    private int _valueAdd;

    private Plot _homePlot;
    [SerializeField] List<EffectGiver> _effectGivers;

    public Effect[] GetEffects() => _effectsContainer.GetComponents<Effect>();

    private void Awake()
    {
        _homePlot = GetComponentInParent<Plot>();
        _effectGivers = new List<EffectGiver>(GetComponents<EffectGiver>());
    }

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
        ResetValues();
    }

    private void ResetValues()
    {
        _colors.AddRange(PlantSO.Colors);
        _maxGrowth = PlantSO.MaxGrowth;
        _growth = PlantSO.Growth;
        _value = PlantSO.Value;
        _stage = 1;
        _tier = PlantSO.Tier;
        _chainConnections = 0;
        QueueForRegression = false;
    }

    public void MovePlantToPlot(Plot plot)
    {
        plot.Plant.CopyValuesTo(plantToCopy: this);
        plot.Plant.CopyEffectsTo(GetComponents<Effect>());
        plot.Plant.OnMovement?.Invoke();
    }

    private void CopyEffectsTo(Effect[] effectsToCopy)
    {
        for (int i = 0; i < effectsToCopy.Length; i++)
        {
            Effect effect = effectsToCopy[i];
            if (effect.Definition.EffectStaysWhenPlantIsMoved)
            {
                _homePlot.gameObject.AddComponent<Effect>().CopyTo(effectToCopy: effect);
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
        InitializeEffectGivers();
    }

    public void SendToGardenPlot(GameObject targetContainer, bool firstTimePlaced, Plot plot, PlantSO plantSO)
    {
        int stage = _stage;
        plot.Plant.InitializePlant(plantSO);
        plot.Plant._stage = stage;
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
        _homePlot = plot;
        transform.parent = parentTarget;
        transform.localPosition = Vector3.zero;
        ClearAllEffects();
    }

    public float GetEffectiveGrowth()
    {
        return _growth + _growthAdd;
    }

    public void AddFlatGrowth(float addGrowth)
    {
        _growthAdd += addGrowth;
    }

    public void AddFlatValue(int addvalue)
    {
        _valueAdd += addvalue;
    }

    public void Grow()
    {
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
    }

    private void ClearAllEffects()
    {
        for (int i = 0; i < _effectGivers.Count; i++)
        {
            _effectGivers[i].RemoveAllActiveEffects();
        }
    }

    private void DetermineGrowth()
    {
        int plantGrowthDelta = 0;

        float clampedGrowth = Mathf.Clamp(_growth + _growthAdd, 0f, 2f);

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

    private void InitializePlant(PlantSO plantSO)
    {
        transform.parent = _homePlot.transform;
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
        _effectGivers = new List<EffectGiver>(GetComponents<EffectGiver>());

        int effectGiversDifference = (_effectGivers.Count - PlantSO.EffectList.Count);
        if (effectGiversDifference > 0)
        {
            for (int i = 0; i < effectGiversDifference; i++)
            {
                Destroy(_effectGivers[^1]);
                _effectGivers.RemoveAt(_effectGivers.Count - 1);
            }
        }
        if (effectGiversDifference < 0)
        {
            for (int i = 0; i < Mathf.Abs(effectGiversDifference); i++)
            {
                EffectGiver newGiver = this.gameObject.AddComponent<EffectGiver>();
                _effectGivers.Add(newGiver);
            }
        }

        for (int i = 0; i < _effectGivers.Count; i++)
        {
            _effectGivers[i].EffectDef = PlantSO.EffectList[i];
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

    private void ResetStats()
    {
        _chainConnections = 0;
        _growthAdd = 0;
        _valueAdd = 0;
        _stage = 1;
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
