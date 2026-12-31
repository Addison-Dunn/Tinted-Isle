using UnityEngine;

public class PlantMoving : MonoBehaviour
{
    private Plot _homePlot;
    private Plant _originalPlant;
    private Transform _entirePlant;

    private void Start()
    {
        _homePlot = GetComponentInParent<Plot>();
        _originalPlant = _homePlot.Plant;
        _entirePlant = _originalPlant.transform.parent;
    }

    public void MovePlantToPlot(Plot plotToMoveTo)
    {
        if (_homePlot == plotToMoveTo)
        {
            _entirePlant.parent = _homePlot.transform;
            _entirePlant.localPosition = Vector3.zero;
            return;
        }

        _originalPlant.OnBeforeMovement?.Invoke();
        plotToMoveTo.Plant.CopyPlant(_originalPlant);
        CopyStatusesToPlot(plotToMoveTo, _homePlot.Statuses.GetEffectComponents());
        plotToMoveTo.Plant.OnMovement?.Invoke();

        _originalPlant.NullPlant();
    }

    public void PickUp(Transform parentTarget)
    {
        _entirePlant.parent = parentTarget;
        _entirePlant.localPosition = Vector3.zero;
    }

    private void CopyStatusesToPlot(Plot plotToCopyTo, EffectComponent[] statusesToCopy)
    {
        for (int i = 0; i < statusesToCopy.Length; i++)
        {
            EffectComponent status = statusesToCopy[i];
            if (status.FollowPlant)
            {
                plotToCopyTo.Statuses.AddCopiedStatus(status);
                status.RemoveEffect();
            }
        }
    }
}
