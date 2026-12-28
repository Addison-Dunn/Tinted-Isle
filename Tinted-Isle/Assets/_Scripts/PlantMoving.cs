using UnityEngine;

public class PlantMoving : MonoBehaviour
{
    private Plot _homePlot;
    private Plant _originalPlant;

    private void Start()
    {
        _homePlot = GetComponentInParent<Plot>();
        _originalPlant = _homePlot.Plant;
    }

    public void MovePlantToPlot(Plot plotToMoveTo)
    {
        if (_homePlot == plotToMoveTo)
        {
            transform.parent = _homePlot.transform;
            transform.localPosition = Vector3.zero;
            return;
        }

        plotToMoveTo.Plant.CopyPlant(_originalPlant);
        CopyStatusesToPlot(plotToMoveTo, _homePlot.Statuses.GetEffectComponents());
        plotToMoveTo.Plant.OnMovement?.Invoke();

        _originalPlant.NullPlant();
    }

    public void PickUp(Transform parentTarget)
    {
        transform.parent = parentTarget;
        transform.localPosition = Vector3.zero;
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
