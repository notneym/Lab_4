using System;
using System.Collections.Generic;
using UnityEngine;


using System.Collections.Generic;
using UnityEngine;

public class GlobalGameStorage : MonoBehaviour
{
    public static GlobalGameStorage Instance { get; private set; }

    [Header("Current Run")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private float levelTimeLimit = 20f;

    public int RemainingLives { get; private set; }
    public int LostLivesCount { get; private set; }
    public float LevelTime { get; private set; }
    public int CollectedCoins { get; private set; }
    public float LevelTimeLimit => levelTimeLimit;
    public bool IsGameLost { get; private set; }
    public bool IsLevelFinished { get; private set; }

    public event Action OnGameLost;
    public event Action OnStatsChanged;
    public event Action OnLevelFinished;

    [Serializable]
    public class RecordEntry
    {
        public string login;
        public int coins;
        public float time;
        public int collisions;
    }

    public List<RecordEntry> Records { get; private set; } = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        ResetCurrentRun();
    }

    private void Update()
    {
        if (IsGameLost || IsLevelFinished)
            return;

        LevelTime += Time.deltaTime;
        OnStatsChanged?.Invoke();

        if (LevelTime >= levelTimeLimit)
        {
            LevelTime = levelTimeLimit;
            TriggerLose();
        }
    }

    public void ResetCurrentRun()
    {
        RemainingLives = maxLives;
        LostLivesCount = 0;
        LevelTime = 0f;
        CollectedCoins = 0;
        IsGameLost = false;
        IsLevelFinished = false;
        Time.timeScale = 1f;
        OnStatsChanged?.Invoke();
    }

    public void LoseLife()
    {
        if (IsGameLost || IsLevelFinished)
            return;

        RemainingLives--;
        LostLivesCount++;
        OnStatsChanged?.Invoke();

        if (RemainingLives <= 0)
        {
            RemainingLives = 0;
            TriggerLose();
        }
    }

    public void AddCoin()
    {
        if (IsGameLost || IsLevelFinished)
            return;

        CollectedCoins++;
        OnStatsChanged?.Invoke();
    }

    public void FinishLevel()
    {
        if (IsGameLost || IsLevelFinished)
            return;

        IsLevelFinished = true;
        SaveRunToRecords();
        OnStatsChanged?.Invoke();
        OnLevelFinished?.Invoke();
    }

    private void TriggerLose()
    {
        if (IsGameLost || IsLevelFinished)
            return;

        IsGameLost = true;
        SaveRunToRecords();
        OnStatsChanged?.Invoke();
        OnGameLost?.Invoke();
    }

    private void SaveRunToRecords()
    {
        string login = "Player";

        if (PlayerSession.Instance != null && !string.IsNullOrWhiteSpace(PlayerSession.Instance.PlayerLogin))
            login = PlayerSession.Instance.PlayerLogin;

        if (LevelTime <= 0f && CollectedCoins <= 0 && LostLivesCount <= 0)
            return;

        Records.Add(new RecordEntry
        {
            login = login,
            coins = CollectedCoins,
            time = LevelTime,
            collisions = LostLivesCount
        });

        Records.Sort((a, b) => a.time.CompareTo(b.time));

        if (Records.Count > 10)
            Records.RemoveRange(10, Records.Count - 10);
    }
}