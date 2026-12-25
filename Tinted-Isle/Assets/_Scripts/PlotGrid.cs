using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(PlotSpriteRef))]
public class PlotGrid : MonoBehaviour
{
    public static PlotGrid Instance;

    private Plot[] allPlots;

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

    public T GetTargetAt<T>(Vector2Int coordinates) where T : class
    {
        for (int i = 0; i < allPlots.Length; i++)
        {
            Plot plotToEvaluate = allPlots[i];
            if (plotToEvaluate.Coords == coordinates)
            {
                if (plotToEvaluate is T plot)
                {
                    return plot;
                }
                return plotToEvaluate.Plant as T;
            }
        }
        return null;
    }

    /*public Plot GetPlotAt(Vector2Int coordinates)
    {
        for (int i = 0; i < allPlots.Length; i++)
        {
            Plot plotToEvaluate = allPlots[i];
            if (plotToEvaluate.Coords == coordinates)
            {
                return plotToEvaluate;

            }
        }
        return null;
    }*/

    public T GetPlotInDirection<T>(Vector2Int origin, Vector2Int dir) where T : class
    {
        return GetTargetAt<T>(origin + dir);
    }

    public List<T> GetPlotsInDirection<T>(Vector2Int origin, Vector2Int dir, int steps) where T : class
    {
        List<T> plotResults = new();

        for (int i = 1; i <= steps; i++)
        {
            T plot = GetTargetAt<T>(origin + dir * i);
            if (plot != null)
            {
                plotResults.Add(plot);
            }
        }
        return plotResults;
    }

    public List<T> GetPlotsOrthogonally<T>(Vector2Int origin, int steps) where T : class
    {
        List<T> plotResults = new();

        if (steps == 1) // save on making a bunch of useless lists
        {
            T plot = GetPlotInDirection<T>(origin, Vector2Int.up);
            if (plot != null)
            {
                plotResults.Add(plot);
            }
            plot = GetPlotInDirection<T>(origin, Vector2Int.right);
            if (plot != null)
            {
                plotResults.Add(plot);
            }
            plot = GetPlotInDirection<T>(origin, Vector2Int.down);
            if (plot != null)
            {
                plotResults.Add(plot);
            }
            plot = GetPlotInDirection<T>(origin, Vector2Int.left);
            if (plot != null)
            {
                plotResults.Add(plot);
            }
            return plotResults;
        }

        plotResults.AddRange(GetPlotsInDirection<T>(origin, Vector2Int.up, steps));
        plotResults.AddRange(GetPlotsInDirection<T>(origin, Vector2Int.right, steps));
        plotResults.AddRange(GetPlotsInDirection<T>(origin, Vector2Int.down, steps));
        plotResults.AddRange(GetPlotsInDirection<T>(origin, Vector2Int.left, steps));

        return plotResults;
    }

    public List<T> GetPlotsDiagonally<T>(Vector2Int origin, int steps) where T : class
    {
        List<T> plotResults = new();

        if (steps == 1) // save on making a bunch of useless lists
        {
            plotResults.Add(GetPlotInDirection<T>(origin, Vector2Int.up + Vector2Int.left));
            plotResults.Add(GetPlotInDirection<T>(origin, Vector2Int.up + Vector2Int.right));
            plotResults.Add(GetPlotInDirection<T>(origin, Vector2Int.down + Vector2Int.left));
            plotResults.Add(GetPlotInDirection<T>(origin, Vector2Int.down + Vector2Int.right));
            return plotResults;
        }

        plotResults.AddRange(GetPlotsInDirection<T>(origin, Vector2Int.up + Vector2Int.left, steps));
        plotResults.AddRange(GetPlotsInDirection<T>(origin, Vector2Int.up + Vector2Int.right, steps));
        plotResults.AddRange(GetPlotsInDirection<T>(origin, Vector2Int.down + Vector2Int.left, steps));
        plotResults.AddRange(GetPlotsInDirection<T>(origin, Vector2Int.down + Vector2Int.right, steps));

        return plotResults;
    }

    public List<T> GetPlotsInRing<T>(Vector2Int origin, int steps) where T : class
    {
        List<T> plotResults = new();

        plotResults.AddRange(GetPlotsOrthogonally<T>(origin, steps));
        plotResults.AddRange(GetPlotsDiagonally<T>(origin, steps));

        return plotResults;
    }

    public List<T> GetPlotsInRadius<T>(Vector2Int origin, float radius) where T : class
    {
        List<T> plotResults = new();

        for (int i = 0; i < allPlots.Length; i++)
        {
            Plot plotToEvaluate = allPlots[i];
            float distance = (plotToEvaluate.Coords - origin).magnitude;
            if (distance <= radius && plotToEvaluate.Coords != origin)
            {
                if (plotToEvaluate is T plot)
                {
                    plotResults.Add(plot);
                }
                else
                {
                    plotResults.Add(plotToEvaluate.Plant as T);
                }
            }
        }
        return plotResults;
    }

    [ContextMenu("Initialize Array")]
    private void InitializeArray()
    {
        allPlots = GetComponentsInChildren<Plot>();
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
                Plot plot = allPlots[index];

                plot.transform.position = new(x + offset, y + offset);
                plot.name = "Plot_" + (index + 1);
            }
        }
    }
}
