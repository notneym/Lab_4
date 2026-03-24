using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject loginPanel;
    public GameObject mainMenuPanel;
    public GameObject recordsPanel;

    [Header("Login")]
    public TMP_InputField loginInput;

    private void Start()
    {
        recordsPanel.SetActive(false);

        bool hasLogin =
            PlayerSession.Instance != null &&
            !string.IsNullOrWhiteSpace(PlayerSession.Instance.PlayerLogin) &&
            PlayerSession.Instance.PlayerLogin != "Player";

        if (hasLogin)
        {
            loginPanel.SetActive(false);
            mainMenuPanel.SetActive(true);
        }
        else
        {
            loginPanel.SetActive(true);
            mainMenuPanel.SetActive(false);
        }
    }

    public void ConfirmLogin()
    {
        string enteredLogin = loginInput.text.Trim();

        if (string.IsNullOrEmpty(enteredLogin))
            enteredLogin = "Player";

        if (PlayerSession.Instance != null)
            PlayerSession.Instance.PlayerLogin = enteredLogin;

        loginPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
        recordsPanel.SetActive(false);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void ShowRecords()
    {
        mainMenuPanel.SetActive(false);
        recordsPanel.SetActive(true);
    }

    public void HideRecords()
    {
        recordsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}