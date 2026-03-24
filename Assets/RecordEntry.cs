[System.Serializable]
public class RecordEntry
{
    public string Login;
    public float Time;
    public int Collisions;
    public int Coins;

    public RecordEntry(string login, float time, int collisions, int coins)
    {
        Login = login;
        Time = time;
        Collisions = collisions;
        Coins = coins;
    }
}