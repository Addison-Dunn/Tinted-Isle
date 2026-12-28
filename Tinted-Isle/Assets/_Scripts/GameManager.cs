using UnityEngine;
using UnityEngine.Events;
public class GameManager : MonoBehaviour
{
    [HideInInspector] public UnityEvent BeforeUpdateGrowth;
    [HideInInspector]public UnityEvent UpdateGrowth;
    [Header("Day Attributes")]
    public bool startDayOnAwake;
    public float dayLength;
    public GameObject Garden;
    bool dayInProgress;

    [Header("Clock")]
    public GameObject clockPointer;
    public Vector2 pointerStartPos;
    public Vector2 pointerEndPos;

    public float growthTickRate;
    public float elapsedTime;

    [Header("Garden")]
    public Transform gardenParent;

    [Header("Seed & Flower ItemInfo Templates")]
    public ItemInfo EmptySeedItem;
    public ItemInfo EmptyFlowerItem;

    [Header("Geode")]
    [SerializeField] GameObject _geode;

    public GameObject SpawnGeodeOnPlot(Plot plot)
    {
        return Instantiate(_geode, plot.transform.position, Quaternion.identity, plot.Plant.transform.parent);
    }

    private void Start()
    {
        if (startDayOnAwake)
        {
            DayStart();
        }
    }
    private void Update()
    {
        if (dayInProgress)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / dayLength;
            clockPointer.transform.localPosition = Vector2.Lerp(pointerStartPos, pointerEndPos, t);
            if (elapsedTime >= dayLength)
            {
                elapsedTime = 0;

                DayStart();
            }
        }
    }
    private async void DayStart()
    {
        BeforeUpdateGrowth?.Invoke();
        await Awaitable.NextFrameAsync();
        UpdateGrowth?.Invoke();
        dayInProgress = true;
    }
}
