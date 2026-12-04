
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("Pause UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject pauseButton;

    [Header("Settings UI")]
    [SerializeField] private GameObject settingsPanel;

    [Header("Gameplay UI")]
    [SerializeField] private GameObject gameplayHUD;

    [Header("Player References")]
    [SerializeField] private InspectionUIController inspectionController;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private bool isPaused = false;
    private bool previousHudState;

    private CursorLockMode previousCursorLockMode;
    private bool previousCursorVisibility;

    public bool IsPaused => isPaused;

    private void Start()
    {
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void PauseGame()
    {
        if (isPaused)
            return;

        if (inspectionController != null && inspectionController.IsOpen)
            return;

        isPaused = true;

        if (gameplayHUD != null)
        {
            previousHudState = gameplayHUD.activeSelf;
            gameplayHUD.SetActive(false);
        }

        previousCursorLockMode = Cursor.lockState;
        previousCursorVisibility = Cursor.visible;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;

        if (pauseButton != null)
            pauseButton.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (gameplayHUD != null)
            gameplayHUD.SetActive(previousHudState);

        if (pauseButton != null)
            pauseButton.SetActive(true);

        Cursor.lockState = previousCursorLockMode;
        Cursor.visible = previousCursorVisibility;

        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuSceneName);
    }


}
