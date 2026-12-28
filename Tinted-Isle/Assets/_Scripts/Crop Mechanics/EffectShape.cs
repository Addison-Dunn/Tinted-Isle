using System;
using System.Collections.Generic;
using System.Linq;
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
    [SerializeField] BasicShape[] _shapes;
    [Tooltip("'Self' is already excluded from all other shapes")]
    [SerializeField] BasicShape[] _shapeMasks;
    [SerializeField] bool _filterForCrops;
    [SerializeField] bool _filterForColor;
    [Tooltip("Will filter out any plant that doesn't share the exact color identity as the source")]
    [SerializeField] bool _sameColorAsSource;
    [SerializeField] bool _everyColorOtherThanSource;
    [SerializeField] List<PlantColor> _colorsToFilterFor;
    [SerializeField] bool _filterForTier;
    [SerializeField] int _tierToFilterFor;
    [SerializeField] bool _randomInShape;
    [SerializeField] int _howManyRandom;

    public List<Plot> GetPlotsInShape(Vector3 origin)
    {
        return GetPlotsInShape(new Vector2Int((int)origin.x, (int)origin.y));
    }

    public List<Plot> GetPlotsInShape(Vector2Int origin)
    {
        List<Plot> plotResults = new();

        for (int i = 0; i < _shapes.Length; i++)
        {
            plotResults.AddRange(ShapeToGrid(_shapes[i], origin));
        }

        PlantFilters(ref plotResults, origin);

        if (_randomInShape && plotResults.Count > 0)
        {
            return GetRandomPlots(plotResults);
        }

        return plotResults;
    }

    private void PlantFilters(ref List<Plot> plotResults, Vector2Int origin)
    {
        if (!_filterForCrops)
        {
            return;
        }

        CropsFilter(ref plotResults);

        if (_filterForTier)
        {
            TierFilter(ref plotResults);
        }

        if (_filterForColor)
        {
            ColorFilter(ref plotResults, origin);
        }
    }

    // Unless I'm not thinking far enough ahead, I'm pretty sure if we're using crop filter, we're applying
    // the effect onto the crop itself, so we're going to just assume T is Plant
    // if the effect target is a plant, use this to remove all plots and return plants
    private void CropsFilter(ref List<Plot> plotResults)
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
            if (plot.Plant.Tier != _tierToFilterFor)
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
            Plant sourcePlant = PlotGrid.Instance.GetPlotAt(origin).Plant;
            if (_sameColorAsSource)
            {
                if (plot.Plant.Colors != sourcePlant.Colors)
                {
                    plotResults.Remove(plot);
                    i--;
                }
                continue;
            }

            if (_everyColorOtherThanSource)
            {
                List<PlantColor> colors1 = plot.Plant.Colors;
                List<PlantColor> colors2 = sourcePlant.Colors;
                if (colors1.Count == colors2.Count)
                {
                    for (int c = 0; c < colors1.Count; c++)
                    {
                        if (!colors1.Contains(colors2[c]))
                        {
                            break;
                        }
                        plotResults.Remove(plot);
                        i--;
                    }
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
            if (colorIsPresent) // isn't this supposed to be if !colorIsPresent??
            {
                plotResults.Remove(plot);
                i--;
            }
        }
    }

    private List<Plot> GetRandomPlots(List<Plot> possiblePlots)
    {
        List<Plot> randomResults = new();
        for (int i = 0; i < _howManyRandom; i++)
        {
            int randomIndex = Random.Range(0, possiblePlots.Count);
            randomResults.Add(possiblePlots[randomIndex]);
            possiblePlots.Remove(possiblePlots[randomIndex]);
        }
        return randomResults;
    }

    private List<Plot> ShapeToGrid(BasicShape shape, Vector2Int origin)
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

        List<Plot> plotsInShape = shape.Type switch
        {
            ShapeType.Line => PlotGrid.Instance.GetPlotsInDirection(origin + offset, shape.Direction, steps),
            ShapeType.Orthogonal => PlotGrid.Instance.GetPlotsOrthogonally(origin + offset, steps),
            ShapeType.Diagonal => PlotGrid.Instance.GetPlotsDiagonally(origin + offset, steps),
            ShapeType.Surrounding => PlotGrid.Instance.GetPlotsInRing(origin + offset, steps),
            ShapeType.Radius => PlotGrid.Instance.GetPlotsInRadius(origin + offset, shape.Radius),
            _ => null
        };

        return plotsInShape;
    }

    [Serializable]
    public struct BasicShape
    {
        public ShapeType Type;
        [Tooltip("Positional offset of the shape")]
        public Vector2Int Offset;
        [Tooltip("Direction is only applicable to 'Line'")]
        public Vector2Int Direction;
        [Tooltip("Steps is non-applicable to 'Self', 'Dot', or 'Radius'")]
        [Min(1)]
        public int Steps;
        [Tooltip("Only applicable to 'Radius'")]
        public float Radius;
    }
}