using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(PointSensor))]
public class Button : MonoBehaviour
{
    [SerializeField] private UnityEvent onButtonPress;

    public PointSensor ps;
    bool hovered => ps.Hovered;
    private PointAndClick pointAndClick;
    private void Awake()
    {
        pointAndClick = FindFirstObjectByType<PointAndClick>();
    }

    private void OnEnable()
    {
        pointAndClick.onClickPush.AddListener(OnClick);
    }

    private void OnDisable()
    {
        pointAndClick.onClickPush.RemoveListener(OnClick);
    }

    void OnClick()
    {
        if (hovered)
        {
            onButtonPress?.Invoke();
        }
    }
}
