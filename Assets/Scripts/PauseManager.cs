
using UnityEngine;
using UnityEngine.SceneManagement;
using FirstPersonMobileTools.DynamicFirstPerson;
using FirstPersonMobileTools.Utility;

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
    [SerializeField] private GameObject player;
    [SerializeField] private InspectionUIController inspectionController;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private bool isPaused = false;

    private bool previousHudState;
    private bool previousPauseButtonState;

    private Behaviour[] playerControls;
    private bool[] previousControlStates;

    private CursorLockMode previousCursorLockMode;
    private bool previousCursorVisibility;
    private float previousTimeScale;

    public bool IsPaused => isPaused;

    private void Awake()
    {
        if (player != null)
        {
            playerControls = new Behaviour[]
            {
                player.GetComponent<CameraLook>(),
                player.GetComponent<MovementController>(),
                player.GetComponent<FovKick>()
            };
        }
        else
        {
            Debug.LogError("Player is NOT assigned in PauseManager!");
        }
    }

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

        EnterPause();

        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    public void PauseForSuspectSelection()
    {
        if (isPaused)
            return;

        EnterPause();

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    private void EnterPause()
    {
        isPaused = true;

        previousTimeScale = Time.timeScale;
        previousCursorLockMode = Cursor.lockState;
        previousCursorVisibility = Cursor.visible;

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (gameplayHUD != null)
        {
            previousHudState = gameplayHUD.activeSelf;
            gameplayHUD.SetActive(false);
        }

        if (pauseButton != null)
        {
            previousPauseButtonState = pauseButton.activeSelf;
            pauseButton.SetActive(false);
        }

        if (playerControls != null)
        {
            previousControlStates = new bool[playerControls.Length];

            for (int i = 0; i < playerControls.Length; i++)
            {
                if (playerControls[i] == null)
                    continue;

                previousControlStates[i] = playerControls[i].enabled;
                playerControls[i].enabled = false;
            }
        }
    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        RestoreGameplay();
    }

    public void ResumeFromSuspectSelection()
    {
        if (!isPaused)
            return;

        RestoreGameplay();
    }

    private void RestoreGameplay()
    {
        if (gameplayHUD != null)
            gameplayHUD.SetActive(previousHudState);

        if (pauseButton != null)
            pauseButton.SetActive(previousPauseButtonState);

        if (playerControls != null && previousControlStates != null)
        {
            for (int i = 0; i < playerControls.Length; i++)
            {
                if (playerControls[i] == null)
                    continue;

                playerControls[i].enabled = previousControlStates[i];
            }
        }

        Cursor.lockState = previousCursorLockMode;
        Cursor.visible = previousCursorVisibility;

        Time.timeScale = previousTimeScale;

        isPaused = false;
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

    private void OnDestroy()
    {
        if (isPaused)
            Time.timeScale = previousTimeScale;
    }
}
