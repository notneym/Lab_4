using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameHUD : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private TextMeshProUGUI statsText;

    [Header("Result Panel")]
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private TextMeshProUGUI completeTitleText;
    [SerializeField] private TextMeshProUGUI resultText;

    [Header("Records")]
    [SerializeField] private GameObject recordsPanel;

    private void Start()
    {
        if (GlobalGameStorage.Instance != null)
        {
            GlobalGameStorage.Instance.ResetCurrentRun();
            GlobalGameStorage.Instance.OnStatsChanged += UpdateHUD;
            GlobalGameStorage.Instance.OnGameLost += OnGameLost;
            GlobalGameStorage.Instance.OnLevelFinished += OnLevelFinished;
        }

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        if (recordsPanel != null)
            recordsPanel.SetActive(false);

        Time.timeScale = 1f;
        UpdateHUD();
    }

    private void OnDestroy()
    {
        if (GlobalGameStorage.Instance != null)
        {
            GlobalGameStorage.Instance.OnStatsChanged -= UpdateHUD;
            GlobalGameStorage.Instance.OnGameLost -= OnGameLost;
            GlobalGameStorage.Instance.OnLevelFinished -= OnLevelFinished;
        }
    }

    private void UpdateHUD()
    {
        if (statsText == null || GlobalGameStorage.Instance == null)
            return;

        float timeLeft = Mathf.Max(0f, GlobalGameStorage.Instance.LevelTimeLimit - GlobalGameStorage.Instance.LevelTime);

        statsText.text =
            $"Lives: {GlobalGameStorage.Instance.RemainingLives}\n" +
            $"Coins: {GlobalGameStorage.Instance.CollectedCoins}\n" +
            $"Collisions: {GlobalGameStorage.Instance.LostLivesCount}\n" +
            $"Time Left: {timeLeft:F1}";
    }

    private void OnLevelFinished()
    {
        ShowResult(
            "Рівень завершено!",
            $"Player: {GetLogin()}\n" +
            $"Time: {GlobalGameStorage.Instance.LevelTime:F1}\n" +
            $"Collisions: {GlobalGameStorage.Instance.LostLivesCount}\n" +
            $"Coins: {GlobalGameStorage.Instance.CollectedCoins}"
        );
    }

    private void OnGameLost()
    {
        ShowResult(
            "Гру завершено",
            $"Player: {GetLogin()}\n" +
            $"Time: {GlobalGameStorage.Instance.LevelTime:F1}\n" +
            $"Collisions: {GlobalGameStorage.Instance.LostLivesCount}\n" +
            $"Coins: {GlobalGameStorage.Instance.CollectedCoins}"
        );
    }

    private void ShowResult(string title, string body)
    {
        Time.timeScale = 0f;

        if (recordsPanel != null)
            recordsPanel.SetActive(false);

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);

        if (completeTitleText != null)
            completeTitleText.text = title;

        if (resultText != null)
            resultText.text = body;
    }

    private string GetLogin()
    {
        if (PlayerSession.Instance != null && !string.IsNullOrWhiteSpace(PlayerSession.Instance.PlayerLogin))
            return PlayerSession.Instance.PlayerLogin;

        return "Player";
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void ShowRecords()
    {
        if (statsText != null)
            statsText.gameObject.SetActive(false);

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        if (recordsPanel != null)
            recordsPanel.SetActive(true);
    }

    public void HideRecords()
    {
        if (recordsPanel != null)
            recordsPanel.SetActive(false);

        if (statsText != null)
            statsText.gameObject.SetActive(true);

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);
    }
}