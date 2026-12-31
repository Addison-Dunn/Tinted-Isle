using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EffectsInfoShower : MonoBehaviour
{
    [SerializeField] Sprite[] _allHappiness;
    [SerializeField] Sprite _emptyPlotWithEffectsIndicator;
    [SerializeField] Image _growthStatusImage;
    [SerializeField] GameObject _effectIconsContainer;
    [SerializeField] GameObject _effectIconPrefab;
    [SerializeField] Vector3 _offset;

    private InputAction _mousePos;
    private InputAction _leftClick;
    private InputAction _rightClick;
    private LayerMask _plotLayerMask;
    private bool _showEffectIcons;

    private void Start()
    {
        _mousePos = InputSystem.actions.FindAction("PointerPos");
        _leftClick = InputSystem.actions.FindAction("Select");
        _rightClick = InputSystem.actions.FindAction("SecondarySelect");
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
                Plot plot = hit.GetComponent<Plot>();
                HoveringOverPlot(plot);
            }
        }
    }

    private void HoveringOverPlot(Plot plot)
    {
        if (_showEffectIcons)
        {
            if (!_effectIconsContainer.activeSelf)
            {
                _effectIconsContainer.SetActive(true);
            }

            _effectIconsContainer.transform.position = Camera.main.WorldToScreenPoint(plot.transform.position) + _offset;

            List<EffectComponent> allEffectComponents = new();
            allEffectComponents.AddRange(plot.Effects.GetEffectComponents());
            allEffectComponents.AddRange(plot.Statuses.GetEffectComponents());

            List<Sprite> effectsToDisplay = new();
            for (int i = 0; i < allEffectComponents.Count; i++)
            {
                Sprite icon = allEffectComponents[i].Effect.Icon;
                if (icon != null)
                {
                    effectsToDisplay.Add(icon);
                }
            }

            List<Transform> childrenInContainer = new();
            for (int i = 0; i < _effectIconsContainer.transform.childCount; i++)
            {
                childrenInContainer.Add(_effectIconsContainer.transform.GetChild(i));
            }

            for (int i = 0; i < childrenInContainer.Count; i++)
            {
                if (effectsToDisplay.Count > i && !childrenInContainer[i].gameObject.activeSelf)
                {
                    childrenInContainer[i].gameObject.SetActive(true);
                }

                if (effectsToDisplay.Count <= i && childrenInContainer[i].gameObject.activeSelf)
                {
                    childrenInContainer[i].gameObject.SetActive(false);
                }
            }

            for (int i = 0; i < effectsToDisplay.Count; i++)
            {
                if (childrenInContainer[i].GetComponent<Image>().sprite != effectsToDisplay[i])
                {
                    childrenInContainer[i].GetComponent<Image>().sprite = effectsToDisplay[i];
                }
            }
            

            if (_rightClick.WasPressedThisFrame())
            {
                _showEffectIcons = false;
                _effectIconsContainer.SetActive(false);
            }

            return;
        }

        if (plot.HasPlant)
        {
            if (!_growthStatusImage.gameObject.activeSelf)
            {
                _growthStatusImage.gameObject.SetActive(true);
            }

            _growthStatusImage.transform.position = Camera.main.WorldToScreenPoint(plot.transform.position) + _offset;

            Sprite happiness = GetPlotHappinessSprite(plot);

            if (_growthStatusImage.sprite != happiness)
            {
                _growthStatusImage.sprite = happiness;
            }

            if (_leftClick.WasPressedThisFrame())
            {
                _showEffectIcons = true;
                _growthStatusImage.gameObject.SetActive(false);
            }
            return;
        }

        if (_growthStatusImage.gameObject.activeSelf)
        {
            _growthStatusImage.gameObject.SetActive(false);
        }

        List<EffectComponent> allEffectComponents_CHANGE = new();
        allEffectComponents_CHANGE.AddRange(plot.Effects.GetEffectComponents());
        allEffectComponents_CHANGE.AddRange(plot.Statuses.GetEffectComponents());

        if (allEffectComponents_CHANGE.Count > 0)
        {
            if (!_growthStatusImage.gameObject.activeSelf)
            {
                _growthStatusImage.gameObject.SetActive(true);
            }
        }
    }

    private Sprite GetPlotHappinessSprite(Plot plot)
    {
        float growth = plot.Plant.StatsComponent.GetEffectiveGrowth();
        Debug.Log($"Growth: {growth}");

        return growth switch
        {
            < 0.5f => _allHappiness[0],
            < 1.0f => _allHappiness[1],
            < 1.5f => _allHappiness[2],
            < 2.0f => _allHappiness[3],
            >= 2 => _allHappiness[4],
            float.NaN => _allHappiness[5] // doing this so it'll give an error and then you'll check this and be like yo what the fuck
        };
    }
}
