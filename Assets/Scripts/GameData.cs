using UnityEngine;

public class GameData : MonoBehaviour
{
    public float StartTime { get; set; }
    public bool IsLaunched { get; set; }
    public bool IsGameOver { get; set; }
    public static GameData Instance { get; private set; }

    GameData()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

}
