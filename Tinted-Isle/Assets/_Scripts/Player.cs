using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance;
    public int Money;
    [SerializeField] TMP_Text moneyCounter;

    //Will also store color mastery, quest progression, etc.
    //This is the script we will be saving and loading from at the end of each day.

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

    private void Update()
    {
        moneyCounter.text = "Spiro: " + Money.ToString();
    }
}
