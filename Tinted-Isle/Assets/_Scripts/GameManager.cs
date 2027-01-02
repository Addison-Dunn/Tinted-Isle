using UnityEngine;
using UnityEngine.Events;
public class GameManager : MonoBehaviour
{
    private const float DayStartHour = 6f;
    private const float DayEndHour = 24f;
    private const float SleepHour = 21f;

    public float CurrentHour => Mathf.Lerp(DayStartHour, DayEndHour, elapsedTime / dayLength);
    public bool CanSleep => !UseOldTimeSystem && CurrentHour >= SleepHour;

    [HideInInspector] public UnityEvent BeforeUpdateGrowth;
    [HideInInspector]public UnityEvent UpdateGrowth;
    [Header("Day Attributes")]
    public bool startDayOnAwake;
    // TODO: Remove the old time system and this toggle if the new one works
    [Tooltip("DEBUG!!! On is the old night system and off is the new night.")]
    public bool UseOldTimeSystem;
    public float dayLength;
    [Tooltip("DEBUG!!! The hour that Set Time jumps to. 6 is 6am, 21 is 9pm and 24 is midnight.")]
    [SerializeField, Range(DayStartHour, DayEndHour)] float _debugHour = DayStartHour;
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

    // Will be called when the player goes to sleep
    [ContextMenu("End Day")]
    public void EndDay()
    {
        dayInProgress = false;
        elapsedTime = 0;
        DayStart();
    }

    // Jumps to the debug hour so we don't have to wait when testing
    [ContextMenu("Set Time")]
    private void SetTime()
    {
        if (!Application.isPlaying) return;

        elapsedTime = Mathf.InverseLerp(DayStartHour, DayEndHour, _debugHour) * dayLength;
        dayInProgress = true;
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
                if (UseOldTimeSystem)
                {
                    elapsedTime = 0;

                    DayStart();
                }
                else
                {
                    dayInProgress = false;
                }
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
