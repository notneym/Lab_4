using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RecordsList
{
    public List<RecordEntry> Records = new List<RecordEntry>();
}

public class RecordsManager : MonoBehaviour
{
    public static RecordsManager Instance;

    private const string RecordsKey = "GAME_RECORDS";
    private RecordsList recordsList = new RecordsList();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadRecords();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddRecord(string login, float time, int collisions, int coins)
    {
        recordsList.Records.Add(new RecordEntry(login, time, collisions, coins));
        recordsList.Records.Sort((a, b) => a.Time.CompareTo(b.Time));

        if (recordsList.Records.Count > 10)
        {
            recordsList.Records.RemoveRange(10, recordsList.Records.Count - 10);
        }

        SaveRecords();
    }

    public List<RecordEntry> GetRecords()
    {
        return recordsList.Records;
    }

    private void SaveRecords()
    {
        string json = JsonUtility.ToJson(recordsList);
        PlayerPrefs.SetString(RecordsKey, json);
        PlayerPrefs.Save();
    }

    private void LoadRecords()
    {
        if (PlayerPrefs.HasKey(RecordsKey))
        {
            string json = PlayerPrefs.GetString(RecordsKey);
            recordsList = JsonUtility.FromJson<RecordsList>(json);

            if (recordsList == null)
                recordsList = new RecordsList();
        }
    }
}