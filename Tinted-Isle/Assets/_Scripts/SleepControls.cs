using UnityEngine;
using UnityEngine.UI;

public class SleepControls : MonoBehaviour
{
    [SerializeField] Button _sleepButton;

    private GameManager _gameManager;

    private void Awake()
    {
        _sleepButton.gameObject.SetActive(false);
    }

    private void Start()
    {
        _gameManager = FindFirstObjectByType<GameManager>();
        _sleepButton.onClick.AddListener(_gameManager.EndDay);
    }

    private void Update()
    {
        _sleepButton.gameObject.SetActive(_gameManager.CanSleep);
    }
}
