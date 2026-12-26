using UnityEngine;

public class PlantStatsHandler : MonoBehaviour
{
    private Plant _plant;
    [SerializeField] float _growthAdd;
    [SerializeField] float _valueAdd;

    public float GetEffectiveGrowth() => _plant.BaseGrowth + _growthAdd;

    public void CopyBenefits(Plant plantToCopyFrom)
    {
        _growthAdd = plantToCopyFrom.StatsComponent._growthAdd;
        _valueAdd = plantToCopyFrom.StatsComponent._valueAdd;
    }

    public void ChangeFlatGrowth(float changeGrowth)
    {
        _growthAdd += changeGrowth;
    }

    public void ChangeFlatValue(int changeValue)
    {
        _valueAdd += changeValue;
    }

    public bool Regression(ref bool queuedForReqression)
    {
        if (queuedForReqression)
        {
            queuedForReqression = false;
            return true;
        }
        return false;
    }

    public bool Growth(out int stageIncrease)
    {
        stageIncrease = 0;

        float clampedGrowth = Mathf.Clamp(GetEffectiveGrowth(), 0f, 2f);

        if (clampedGrowth <= 1f)
        {
            stageIncrease = Random.value <= clampedGrowth ? 1 : 0;
        }
        else if (clampedGrowth <= 2)
        {
            stageIncrease = Random.value + 1 <= clampedGrowth ? 2 : 1;
        }

        return (stageIncrease > 0);
    }

    private void Awake()
    {
        _plant = GetComponent<Plant>();
    }
}
