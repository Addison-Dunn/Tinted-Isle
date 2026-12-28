using System;
using UnityEngine;
using Random = UnityEngine.Random;

public enum ConditionType
{
    None,
    Color,
    Moisture,
    Chance,
    EffectiveGrowth,
    Chain,
}

[Serializable]
public class EffectCondition
{
    [SerializeField] ConditionType Type;
    [SerializeField] PlantColor[] validColors;
    [SerializeField] Moisture validMoisture;
    [SerializeField] float chance;
    [SerializeField] float validGrowth;
    [SerializeField] bool validGrowthOrHigher;

    public virtual bool CheckCondition(Plot plot)
    {
        return Type switch
        {
            ConditionType.None => true,
            ConditionType.Color => ColorCondition(plot),
            ConditionType.Moisture => MoistureCondition(plot),
            ConditionType.Chance => ChanceCondition(),
            ConditionType.EffectiveGrowth => EffectiveGrowthCondition(plot),
            ConditionType.Chain => ChainCondition(plot),
            _ => false
        };
    }

    private bool ColorCondition(Plot plot)
    {
        if (!TryGetPlant(plot, out Plant plant))
        {
            return false;
        }

        for (int i = 0; i < validColors.Length; i++)
        {
            if (plant.Colors.Contains(validColors[i]))
            {
                return true;
            }
        }
        return false;
    }

    private bool MoistureCondition(Plot plot)
    {
        if (plot.Moisture == validMoisture)
        {
            return true;
        }
        return false;
    }

    private bool ChanceCondition()
    {
        return Random.value <= chance;
    }

    private bool EffectiveGrowthCondition(Plot plot)
    {
        if (!TryGetPlant(plot, out Plant plant))
        {
            return false;
        }

        bool lessThanValidGrowth = plant.StatsComponent.GetEffectiveGrowth() < validGrowth;

        return validGrowthOrHigher switch
        {
            true => !lessThanValidGrowth,
            false => lessThanValidGrowth
        };
    }

    private bool ChainCondition(Plot plot)
    {
        if (!TryGetPlant(plot, out Plant plant))
        {
            return false;
        }

        return plant.ChainConnections > 0;
    }

    private bool TryGetPlant(Plot plot, out Plant plant)
    {
        plant = plot.Plant;
        if (plant == null)
        {
            return false;
        }
        return true;
    }
}