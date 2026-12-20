using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "PlantSO")]
public class PlantSO : ScriptableObject 
{
    [Header("Sprites")]
    public Sprite stage1;
    public Sprite stage2;
    public Sprite stage3;
    public Sprite stage4;
    [Header("harvest")]
    public ItemInfo SeedItemInfo;
    public ItemInfo FlowerItemInfo;
    public GameObject seedItemPrefab;
    public GameObject plantItemPrefab;
    public int maxSeeds;
    public int maxFlowers;

    public List<PlantColor> Colors;
    public float MaxGrowth = 2;
    public float Growth = 0.5f;
    public int Value;
    public int Tier;
    public bool CapMaxMoves;
    public int MaxMoves = 3;

    public List<EffectDefinition> EffectList;

}
