using UnityEngine;

public class GlobalGameData : MonoBehaviour
{
    public static GlobalGameData Instance;

    public string PlayerLogin = "Player";
    public int Lives = 3;
    public int Coins = 0;
    public int CollisionCount = 0;
    public float LevelTime = 0f;
    public bool LevelFinished = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ResetLevelStats()
    {
        Coins = 0;
        CollisionCount = 0;
        LevelTime = 0f;
        LevelFinished = false;
    }

    public void ResetAllProgress()
    {
        Lives = 3;
        ResetLevelStats();
    }
}