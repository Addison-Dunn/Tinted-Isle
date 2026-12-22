using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance;
    public int Money;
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
}
