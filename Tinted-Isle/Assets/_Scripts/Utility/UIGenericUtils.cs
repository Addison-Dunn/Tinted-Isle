using UnityEngine;

public class UIGenericUtils : MonoBehaviour
{
    public bool IsPaused;
    public void PauseToggle()
    {
        if (IsPaused)
        {
            Time.timeScale = 1.0f;
            //other resume functions
        }
        else
        {
            Time.timeScale = 0.0f;
        }
        IsPaused = !IsPaused;
    }

    public void ToggleObject(GameObject go)
    {
        go.SetActive(!go.activeInHierarchy);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quitting game");
    }
}
