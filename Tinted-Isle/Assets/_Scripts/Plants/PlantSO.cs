using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "PlantSO")]
public class PlantSO : ScriptableObject 
{
    [Header("Sprites")]
    public Sprite Seed;
    public Sprite Stage1;
    public Sprite Stage2;
    public Sprite Stage3;
    public Sprite Stage4;
    public Sprite Flower;
    [Header("harvest")]
    public int MaxSeeds;
    public int MaxFlowers;

    public List<PlantColor> Colors;
    public float MaxGrowth = 2;
    public float Growth = 0.5f;
    public int Value;
    [Tooltip("How much C4PR sells a seed of this plant for")]
    public int SeedValue;
    public int Tier;
    public bool CapMaxMoves;
    public int MaxMoves = 3;

    public List<EffectDefinition> EffectList;

}
