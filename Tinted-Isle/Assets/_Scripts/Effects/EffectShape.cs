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
    [SerializeField] BasicShape[] shapes;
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
            FilterForCrops(ref plotResults);
        }

        if (filterForTier)
        {
            FilterForTier(ref plotResults);
        }

        if (randomInShape)
        {
            return GetRandomPlots(plotResults);
        }

        return plotResults;
    }

    private void FilterForCrops(ref List<Plot> plotResults)
    {
        for (int i = 0; i < plotResults.Count; i++)
        {
            Plot plot = plotResults[i];
            if (plot.Plant == null)
            {
                plotResults.Remove(plot);
            }
        }
    }

    private void FilterForTier(ref List<Plot> plotResults)
    {
        for (int i = 0; i < plotResults.Count; i++)
        {
            Plot plot = plotResults[i];
            if (plot.Plant != null)
            {
                if (plot.Plant.Tier != tierToFilterFor)
                {
                    plotResults.Remove(plot);
                }
            }
        }
    }

    private List<Plot> GetRandomPlots(List<Plot> plots)
    {
        List<Plot> randomResults = new();
        for (int i = 0; i < howManyRandom; i++)
        {
            int randomIndex = Random.Range(0, plots.Count);
            randomResults.Add(plots[randomIndex]);
            plots.Remove(plots[randomIndex]);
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
    private class BasicShape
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