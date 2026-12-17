using System.Collections.Generic;
using System;
using UnityEngine;
using Random = UnityEngine.Random;

public enum ShapeType
{
    Self,
    Dot,
    Line,
    Orthogonal,
    Diagonal,
    Surrounding,
    Radius,
}
[Serializable]
public class EffectShape
{
    [SerializeField] public BasicShape[] shapes;
    [Tooltip("'Self' is already excluded from all other shapes")]
    [SerializeField] BasicShape[] shapeMasks;
    [SerializeField] bool filterForCrops;
    [SerializeField] bool filterForTier;
    [SerializeField] int tierToFilterFor;
    [SerializeField] bool randomInShape;
    [SerializeField] int howManyRandom;

    public List<Plot> GetPlotsInShape(Vector2Int origin)
    {
        List<Plot> plotResults = new();

        for (int i = 0; i < shapes.Length; i++)
        {
            plotResults.AddRange(ShapeToGridMethod(shapes[i], origin));
        }

        if (filterForCrops)
        {
            CropFilter(ref plotResults);
        }

        if (filterForTier)
        {
            TierFilter(ref plotResults);
        }

        if (randomInShape && plotResults.Count > 0)
        {
            return GetRandomPlots(plotResults);
        }

        return plotResults;
    }

    private void CropFilter(ref List<Plot> plotResults)
    {
        int checkCount = plotResults.Count;
        for (int i = 0; i < checkCount; i++)
        {
            Plot plot = plotResults[i];
            if (!plot.HasPlant)
            {
                plotResults.Remove(plot);
                CropFilter(ref plotResults);
                break;
            }
        }
    }

    private void TierFilter(ref List<Plot> plotResults)
    {
        int checkCount = plotResults.Count;
        for (int i = 0; i < checkCount; i++)
        {
            Plot plot = plotResults[i];
            if (plot.HasPlant && plot.Plant.Tier != tierToFilterFor)
            {
                plotResults.Remove(plot);
                TierFilter(ref plotResults);
                break;
            }
        }
    }

    private List<Plot> GetRandomPlots(List<Plot> possiblePlots)
    {
        List<Plot> randomResults = new();
        for (int i = 0; i < howManyRandom; i++)
        {
            int randomIndex = Random.Range(0, possiblePlots.Count);
            randomResults.Add(possiblePlots[randomIndex]);
            possiblePlots.Remove(possiblePlots[randomIndex]);
        }
        return randomResults;
    }

    private List<Plot> ShapeToGridMethod(BasicShape shape, Vector2Int origin)
    {
        Vector2Int offset = shape.Offset;
        int steps = shape.Steps;

        #region Only one plot
        Plot singlePlot = shape.Type switch
        {
            ShapeType.Self => PlotGrid.Instance.GetPlotAt(origin),
            ShapeType.Dot => PlotGrid.Instance.GetPlotAt(origin + offset),
            _ => null
        };

        if (singlePlot != null)
        {
            List<Plot> singlePlotList = new() // Not thinking too hard about performance at the moment. It can change later
            {
                singlePlot
            };
            return singlePlotList;
        }
        #endregion

        return shape.Type switch
        {
            ShapeType.Line => PlotGrid.Instance.GetPlotsInDirection(origin + offset, shape.Direction, steps),
            ShapeType.Orthogonal => PlotGrid.Instance.GetPlotsOrthogonally(origin + offset, steps),
            ShapeType.Diagonal => PlotGrid.Instance.GetPlotsDiagonally(origin + offset, steps),
            ShapeType.Surrounding => PlotGrid.Instance.GetPlotsInRing(origin + offset, steps),
            ShapeType.Radius => PlotGrid.Instance.GetPlotsInRadius(origin + offset, shape.Radius),
            _ => null
        };
    }

    [Serializable]
    public class BasicShape
    {
        public ShapeType Type;
        [Tooltip("Positional offset of the shape")]
        public Vector2Int Offset;
        [Tooltip("Direction is only applicable to 'Line'")]
        public Vector2Int Direction = Vector2Int.right;
        [Tooltip("Steps is non-applicable to 'Self', 'Dot', or 'Radius'")]
        [Min(1)]
        public int Steps;
        [Tooltip("Only applicable to 'Radius'")]
        public float Radius;
    }
}