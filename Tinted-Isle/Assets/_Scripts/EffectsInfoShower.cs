using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EffectsInfoShower : MonoBehaviour
{
    private InputAction _mousePos;
    private LayerMask _plotLayerMask;

    private void Start()
    {
        _mousePos = InputSystem.actions.FindAction("PointerPos");
        _plotLayerMask = LayerMask.GetMask("Plot");
    }

    private void Update()
    {
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(_mousePos.ReadValue<Vector2>());

        if (!InventoryManager.Instance.IsInventoryOpen)
        {
            Collider2D hit = Physics2D.OverlapPoint(worldPos, _plotLayerMask);
            if (hit != null)
            {
                List<EffectComponent> allEffectComponents = new();
                allEffectComponents.AddRange(hit.GetComponent<Plot>().Effects.GetEffectComponents());
                allEffectComponents.AddRange(hit.GetComponent<Plot>().Statuses.GetEffectComponents());

                for (int i = 0; i < allEffectComponents.Count; i++)
                {
                    Debug.Log(allEffectComponents[i].Name);
                }
            }
        }
    }
}
