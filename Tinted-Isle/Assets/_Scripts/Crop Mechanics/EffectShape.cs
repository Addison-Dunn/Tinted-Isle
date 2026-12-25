using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.UI.Image;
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
    public BasicShape[] Shapes;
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

    public List<T> GetPlotsInShape<T>(Vector3 origin) where T : class
    {
        return GetPlotsInShape<T>(new Vector2Int((int)origin.x, (int)origin.y));
    }

    public List<T> GetPlotsInShape<T>(Vector2Int origin) where T : class
    {
        List<T> plotResults = new();

        for (int i = 0; i < Shapes.Length; i++)
        {
            plotResults.AddRange(ShapeToGridMethod<T>(Shapes[i], origin));
        }

        PlantFilters(ref plotResults, origin);

        if (_randomInShape && plotResults.Count > 0)
        {
            return GetRandomPlots(plotResults);
        }

        return plotResults;
    }

    private void PlantFilters<T>(ref List<T> plotResults, Vector2Int origin) where T : class
    {
        if (plotResults is not List<Plant> plantResults)
        {
            return;
        }

        RemoveEmptyPlants(ref plantResults);

        if (_filterForTier)
        {
            TierFilter(ref plantResults);
        }

        if (_filterForColor)
        {
            ColorFilter(ref plantResults, origin);
        }
    }

    // Unless I'm not thinking far enough ahead, I'm pretty sure if we're using crop filter, we're applying
    // the effect onto the crop itself, so we're going to just assume T is Plant
    // if the effect target is a plant, use this to remove all plots and return plants
    private void RemoveEmptyPlants(ref List<Plant> plotResults)
    {
        for (int i = 0; i < plotResults.Count; i++)
        {
            Plant plant = plotResults[i];
            if (plant.PlantSO == null)
            {
                plotResults.Remove(plant);
                i--;
            }
        }
    }

    private void TierFilter(ref List<Plant> plotResults)
    {
        for (int i = 0; i < plotResults.Count; i++)
        {
            Plant plant = plotResults[i];
            if (plant.PlantSO != null && plant.Tier != _tierToFilterFor)
            {
                plotResults.Remove(plant);
                i--;
            }
        }
    }

    private void ColorFilter(ref List<Plant> plotResults, Vector2Int origin)
    {
        for (int i = 0; i < plotResults.Count; i++)
        {
            Plant plant = plotResults[i];
            Plant sourcePlant = PlotGrid.Instance.GetTargetAt<Plant>(origin);
            if (_sameColorAsSource)
            {
                if (plant.Colors != sourcePlant.Colors)
                {
                    plotResults.Remove(plant);
                    i--;
                }
                continue;
            }

            if (_everyColorOtherThanSource)
            {
                if (plant.Colors == sourcePlant.Colors)
                {
                    plotResults.Remove(plant);
                    i--;
                }
                continue;
            }

            bool colorIsPresent = false;
            for (int c = 0; c < _colorsToFilterFor.Count; c++)
            {
                if (plant.Colors.Contains(_colorsToFilterFor[c]))
                {
                    colorIsPresent = true;
                }
            }
            if (colorIsPresent) // isn't this supposed to be if !colorIsPresent??
            {
                plotResults.Remove(plant);
                i--;
            }
        }
    }

    private List<T> GetRandomPlots<T>(List<T> possiblePlots) where T : class
    {
        List<T> randomResults = new();
        for (int i = 0; i < _howManyRandom; i++)
        {
            int randomIndex = Random.Range(0, possiblePlots.Count);
            randomResults.Add(possiblePlots[randomIndex]);
            possiblePlots.Remove(possiblePlots[randomIndex]);
        }
        return randomResults;
    }

    private List<T> ShapeToGridMethod<T>(BasicShape shape, Vector2Int origin) where T : class
    {
        Vector2Int offset = shape.Offset;
        int steps = shape.Steps;

        #region Only one plot
        T singlePlot = shape.Type switch
        {
            ShapeType.Self => PlotGrid.Instance.GetTargetAt<T>(origin),
            ShapeType.Dot => PlotGrid.Instance.GetTargetAt<T>(origin + offset),
            _ => null
        };

        if (singlePlot != null)
        {
            List<T> singlePlotList = new() // Not thinking too hard about performance at the moment. It can change later
            {
                singlePlot
            };
            return singlePlotList;
        }
        #endregion

        List<T> plotsInShape = shape.Type switch
        {
            ShapeType.Line => PlotGrid.Instance.GetPlotsInDirection<T>(origin + offset, shape.Direction, steps),
            ShapeType.Orthogonal => PlotGrid.Instance.GetPlotsOrthogonally<T>(origin + offset, steps),
            ShapeType.Diagonal => PlotGrid.Instance.GetPlotsDiagonally<T>(origin + offset, steps),
            ShapeType.Surrounding => PlotGrid.Instance.GetPlotsInRing<T>(origin + offset, steps),
            ShapeType.Radius => PlotGrid.Instance.GetPlotsInRadius<T>(origin + offset, shape.Radius),
            _ => null
        }; ;

        for (int i = 0; i < plotsInShape.Count; i++) // clean up null plots
        {
            T plot = plotsInShape[i];
            if (plot == null)
            {
                plotsInShape.Remove(plot);
                i--;
            }
        }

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