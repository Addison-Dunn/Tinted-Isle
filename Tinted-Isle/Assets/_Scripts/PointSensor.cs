using UnityEngine;

public class PointSensor : MonoBehaviour
{
    [HideInInspector] public GameObject MousePosGO;
    public bool Hovered;
    public bool Hoverable;

    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;
    
    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        MousePosGO = FindFirstObjectByType<GameManager>().mousePosGO;
        Hoverable = true;
    }

    private void Update()
    {
        if (!Hoverable)
        {
            Hovered = false;
            spriteRenderer.enabled = false;
            return;
        }

        bool pointerOverlapping = boxCollider.OverlapPoint(MousePosGO.transform.position);
        (Hovered, spriteRenderer.enabled) = pointerOverlapping switch
        {
            true => (true, true),
            false => (false, false),
        };
    }
}
