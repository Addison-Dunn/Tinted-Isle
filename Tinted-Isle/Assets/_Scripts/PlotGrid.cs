using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(PlotSpriteRef))]
public class PlotGrid : MonoBehaviour
{
    public static PlotGrid Instance;

    private Plot[] _allPlots;

    public PlotSpriteRef spriteRef;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(this);
        }

        spriteRef = GetComponent<PlotSpriteRef>();

        InitializeArray();
    }

    public Plot GetPlotAt(Vector3 position)
    {
        Vector2Int coordinates = new((int)position.x, (int)position.y);
        for (int i = 0; i < _allPlots.Length; i++)
        {
            Plot plotToEvaluate = _allPlots[i];
            if (plotToEvaluate.Coords == coordinates)
            {
                return plotToEvaluate;
            }
        }
        return null;
    }

    public Plot GetPlotAt(Vector2Int coordinates)
    {
        for (int i = 0; i < _allPlots.Length; i++)
        {
            Plot plotToEvaluate = _allPlots[i];
            if (plotToEvaluate.Coords == coordinates)
            {
                return plotToEvaluate;
            }
        }
        return null;
    }

    public Plot GetPlotInDirection(Vector2Int origin, Vector2Int dir)
    {
        return GetPlotAt(origin + dir);
    }

    public List<Plot> GetPlotsInDirection(Vector2Int origin, Vector2Int dir, int steps)
    {
        List<Plot> plotResults = new();

        for (int i = 1; i <= steps; i++)
        {
            Plot plot = GetPlotAt(origin + dir * i);
            if (plot != null)
            {
                plotResults.Add(plot);
            }
        }
        return plotResults;
    }

    public List<Plot> GetPlotsOrthogonally(Vector2Int origin, int steps)
    {
        List<Plot> plotResults = new();

        if (steps == 1) // save on making a bunch of useless lists
        {
            Plot plot = GetPlotInDirection(origin, Vector2Int.up);
            if (plot != null)
            {
                plotResults.Add(plot);
            }
            plot = GetPlotInDirection(origin, Vector2Int.right);
            if (plot != null)
            {
                plotResults.Add(plot);
            }
            plot = GetPlotInDirection(origin, Vector2Int.down);
            if (plot != null)
            {
                plotResults.Add(plot);
            }
            plot = GetPlotInDirection(origin, Vector2Int.left);
            if (plot != null)
            {
                plotResults.Add(plot);
            }
            return plotResults;
        }

        plotResults.AddRange(GetPlotsInDirection(origin, Vector2Int.up, steps));
        plotResults.AddRange(GetPlotsInDirection(origin, Vector2Int.right, steps));
        plotResults.AddRange(GetPlotsInDirection(origin, Vector2Int.down, steps));
        plotResults.AddRange(GetPlotsInDirection(origin, Vector2Int.left, steps));

        return plotResults;
    }

    public List<Plot> GetPlotsDiagonally(Vector2Int origin, int steps)
    {
        List<Plot> plotResults = new();

        if (steps == 1) // save on making a bunch of useless lists
        {
            Plot plot = GetPlotInDirection(origin, Vector2Int.up + Vector2Int.left);
            if (plot != null)
            {
                plotResults.Add(plot);
            }
            plot = GetPlotInDirection(origin, Vector2Int.up + Vector2Int.right);
            if (plot != null)
            {
                plotResults.Add(plot);
            }
            plot = GetPlotInDirection(origin, Vector2Int.down + Vector2Int.left);
            if (plot != null)
            {
                plotResults.Add(plot);
            }
            plot = GetPlotInDirection(origin, Vector2Int.down + Vector2Int.right);
            if (plot != null)
            {
                plotResults.Add(plot);
            }
            return plotResults;
        }

        plotResults.AddRange(GetPlotsInDirection(origin, Vector2Int.up + Vector2Int.left, steps));
        plotResults.AddRange(GetPlotsInDirection(origin, Vector2Int.up + Vector2Int.right, steps));
        plotResults.AddRange(GetPlotsInDirection(origin, Vector2Int.down + Vector2Int.left, steps));
        plotResults.AddRange(GetPlotsInDirection(origin, Vector2Int.down + Vector2Int.right, steps));

        return plotResults;
    }

    public List<Plot> GetPlotsInRing(Vector2Int origin, int steps)
    {
        List<Plot> plotResults = new();

        plotResults.AddRange(GetPlotsOrthogonally(origin, steps));
        plotResults.AddRange(GetPlotsDiagonally(origin, steps));

        return plotResults;
    }

    public List<Plot> GetPlotsInRadius(Vector2Int origin, float radius)
    {
        List<Plot> plotResults = new();

        for (int i = 0; i < _allPlots.Length; i++)
        {
            Plot plotToEvaluate = _allPlots[i];
            float distance = (plotToEvaluate.Coords - origin).magnitude;
            if (distance <= radius && plotToEvaluate.Coords != origin)
            {
                plotResults.Add(plotToEvaluate);
            }
        }
        return plotResults;
    }

    [ContextMenu("Update all plot sprites")]
    private void UpdateAllPlotSprites()
    {
        for (int i = 0; i < _allPlots.Length; i++)
        {
            _allPlots[i].ChangeMoisture(0);
        }
    }

    [ContextMenu("Initialize Array")]
    private void InitializeArray()
    {
        _allPlots = GetComponentsInChildren<Plot>();
    }

    [ContextMenu("Sort Plots")]
    private void SortPlots()
    {
        int gridExtents = 7;
        int offset = -3;
        for (int y = 0; y < gridExtents; y++)
        {
            for (int x = 0; x < gridExtents; x++)
            {
                int index = y * gridExtents + x;
                Plot plot = _allPlots[index];

                plot.transform.position = new(x + offset, y + offset);
                plot.name = "Plot_" + (index + 1);
            }
        }
    }
}
