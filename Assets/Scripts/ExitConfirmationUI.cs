
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitConfirmationUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject ExitconfirmationPanel;
    [SerializeField] private FadeController fadeController;

    [Header("Scene")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    public bool IsOpen =>
        ExitconfirmationPanel != null &&
        ExitconfirmationPanel.activeSelf;

    private bool isExiting;

    private void Awake()
    {
        ExitconfirmationPanel.SetActive(false);
    }

    public void Show()
    {
        if (!isExiting)
            ExitconfirmationPanel.SetActive(true);
    }

    public void CancelExit()
    {
        if (!isExiting)
            ExitconfirmationPanel.SetActive(false);
    }

    public void ConfirmExit()
    {
        if (isExiting)
            return;

        StartCoroutine(ExitRoutine());
    }

    private IEnumerator ExitRoutine()
    {
        isExiting = true;
        ExitconfirmationPanel.SetActive(false);

        fadeController.SetBusy(true);

        yield return fadeController.FadeOut();

        SceneManager.LoadScene(mainMenuSceneName);
    }
}
