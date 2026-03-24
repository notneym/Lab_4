using System.Text;
using TMPro;
using UnityEngine;

public class RecordsPanelController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI recordsText;

    private void OnEnable()
    {
        RefreshRecords();
    }

    public void RefreshRecords()
    {
        if (recordsText == null)
            return;

        if (GlobalGameStorage.Instance == null)
        {
            recordsText.text = "Немає сховища гри.";
            return;
        }

        var records = GlobalGameStorage.Instance.Records;

        if (records == null || records.Count == 0)
        {
            recordsText.text = "Рекордів поки немає.";
            return;
        }

        StringBuilder sb = new StringBuilder();

        for (int i = 0; i < records.Count; i++)
        {
            var r = records[i];
            sb.AppendLine($"{i + 1}. {r.login} | Time: {r.time:F1} | Collisions: {r.collisions} | Coins: {r.coins}");
        }

        recordsText.text = sb.ToString();
    }
}