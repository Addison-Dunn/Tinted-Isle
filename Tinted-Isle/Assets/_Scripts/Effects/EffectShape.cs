using System.Collections.Generic;
using System;
using UnityEngine;
using Random = UnityEngine.Random;
using TMPro.EditorUtilities;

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
    [SerializeField] bool filterForColor;
    [Tooltip("Will filter out any plant that doesn't share the exact color identity as the source")]
    [SerializeField] bool sameColorAsSource;
    [SerializeField] bool _everyColorOtherThanSource;
    [SerializeField] List<PlantColor> _colorsToFilterFor;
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

        if (filterForColor)
        {
            ColorFilter(ref plotResults, origin);
        }

        if (randomInShape && plotResults.Count > 0)
        {
            return GetRandomPlots(plotResults);
        }

        return plotResults;
    }

    private void CropFilter(ref List<Plot> plotResults)
    {
        for (int i = 0; i < plotResults.Count; i++)
        {
            Plot plot = plotResults[i];
            if (!plot.HasPlant)
            {
                plotResults.Remove(plot);
                i--;
            }
        }
    }

    private void TierFilter(ref List<Plot> plotResults)
    {
        for (int i = 0; i < plotResults.Count; i++)
        {
            Plot plot = plotResults[i];
            if (plot.HasPlant && plot.Plant.Tier != tierToFilterFor)
            {
                plotResults.Remove(plot);
                i--;
            }
        }
    }

    private void ColorFilter(ref List<Plot> plotResults, Vector2Int origin)
    {
        for (int i = 0; i < plotResults.Count; i++)
        {
            Plot plot = plotResults[i];
            if (plot.HasPlant)
            {
                Plot sourcePlot = PlotGrid.Instance.GetPlotAt(origin);
                if (sameColorAsSource)
                {
                    if (plot.Plant.Colors != sourcePlot.Plant.Colors)
                    {
                        plotResults.Remove(plot);
                        i--;
                    }
                    continue;
                }

                if (_everyColorOtherThanSource)
                {
                    if (plot.Plant.Colors == sourcePlot.Plant.Colors)
                    {
                        plotResults.Remove(plot);
                        i--;
                    }
                    continue;
                }

                bool colorIsPresent = false;
                for (int c = 0; c < _colorsToFilterFor.Count; c++)
                {
                    if (plot.Plant.Colors.Contains(_colorsToFilterFor[c]))
                    {
                        colorIsPresent = true;
                    }
                }
                if (colorIsPresent)
                {
                    plotResults.Remove(plot);
                    i--;
                }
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

        List<Plot>plotsInShape = shape.Type switch
        {
            ShapeType.Line => PlotGrid.Instance.GetPlotsInDirection(origin + offset, shape.Direction, steps),
            ShapeType.Orthogonal => PlotGrid.Instance.GetPlotsOrthogonally(origin + offset, steps),
            ShapeType.Diagonal => PlotGrid.Instance.GetPlotsDiagonally(origin + offset, steps),
            ShapeType.Surrounding => PlotGrid.Instance.GetPlotsInRing(origin + offset, steps),
            ShapeType.Radius => PlotGrid.Instance.GetPlotsInRadius(origin + offset, shape.Radius),
            _ => null
        }; ;

        for (int i = 0; i < plotsInShape.Count; i++) // clean up null plots
        {
            Plot plot = plotsInShape[i];
            if (plot == null)
            {
                plotsInShape.Remove(plot);
                i--;
            }
        }

        return plotsInShape;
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