using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class PointAndClick : MonoBehaviour
{
    public static PointAndClick Instance;

    public GameObject mousePosGO;
    private InputAction clickAction;
    private InputAction rightClickAction;

    public Camera mainCamera;

    public UnityEvent onClickPush;
    public UnityEvent onClickRelease;
    public UnityEvent onRightClickPush;
    public UnityEvent onRightClickRelease;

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
    }
    private void Start()
    {
        clickAction = InputSystem.actions.FindAction("Select");
        rightClickAction = InputSystem.actions.FindAction("SecondarySelect");
    }
    private void Update()
    {
        /*Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mouseWorldPos.z = -8;
        mousePosGO.transform.position = mouseWorldPos;
        if (clickAction.WasPressedThisFrame())
        {
            onClickPush.Invoke();
        }
        if (clickAction.WasReleasedThisFrame())
        {
            onClickRelease.Invoke();
        }

        if (rightClickAction.WasPressedThisFrame())
        {
            onRightClickPush.Invoke();
        }
        if (rightClickAction.WasReleasedThisFrame())
        {
            onRightClickRelease.Invoke();
        }*/
    }
}
