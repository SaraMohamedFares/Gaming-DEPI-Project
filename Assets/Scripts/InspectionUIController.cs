
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using FirstPersonMobileTools.DynamicFirstPerson;
using FirstPersonMobileTools.Utility;

public class InspectionUIController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject inspectionPanel;
    [SerializeField] private Image evidenceImage;
    [SerializeField] private TMP_Text evidenceName;

    [Header("Journal Reference")]
    [SerializeField] private EvidenceJournalManager journalManager;

    [Header("Player Reference")]
    [SerializeField] private GameObject player;

    [Header("Gameplay UI")]
    [SerializeField] private GameObject gameplayHUD;

    private EvidenceData currentEvidence;

    private Behaviour[] playerControls;
    private bool[] previousControlsState;
    private bool previousHudState;

    private CursorLockMode previousCursorLockMode;
    private bool previousCursorVisibility;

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
    }

    private void Start()
    {
        inspectionPanel.SetActive(false);
    }

    public void ShowEvidence(EvidenceData evidence)
    {
        if (evidence == null || inspectionPanel.activeSelf)
            return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPickup();
        }

        currentEvidence = evidence;

        evidenceName.text = evidence.evidenceName;
        evidenceImage.sprite = evidence.evidenceImage;

        PausePlayerControls();
        HideGameplayUI();
        UnlockCursor();

        inspectionPanel.SetActive(true);
    }

    private void PausePlayerControls()
    {
        if (playerControls == null)
            return;

        previousControlsState = new bool[playerControls.Length];

        for (int i = 0; i < playerControls.Length; i++)
        {
            if (playerControls[i] == null)
                continue;

            previousControlsState[i] = playerControls[i].enabled;
            playerControls[i].enabled = false;
        }
    }

    private void HideGameplayUI()
    {
        if (gameplayHUD == null)
            return;

        previousHudState = gameplayHUD.activeSelf;
        gameplayHUD.SetActive(false);
    }

    private void UnlockCursor()
    {
        previousCursorLockMode = Cursor.lockState;
        previousCursorVisibility = Cursor.visible;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ResumePlayerControls()
    {
        if (previousControlsState == null || playerControls == null)
            return;

        for (int i = 0; i < playerControls.Length; i++)
        {
            if (playerControls[i] != null)
                playerControls[i].enabled = previousControlsState[i];
        }
    }

    private void ShowGameplayUI()
    {
        if (gameplayHUD != null)
            gameplayHUD.SetActive(previousHudState);
    }

    private void RestoreCursor()
    {
        Cursor.lockState = previousCursorLockMode;
        Cursor.visible = previousCursorVisibility;
    }

    public void AddCurrentEvidenceToJournal()
    {
        if (currentEvidence == null || journalManager == null)
            return;

        bool alreadyCollected =
            journalManager.HasEvidence(currentEvidence.evidenceID);

        bool added =
            journalManager.AddEvidence(currentEvidence);

        if (GameNotificationUI.Instance != null)
        {
            if (added)
            {
                GameNotificationUI.Instance.ShowMessage(
                    "EVIDENCE ADDED TO JOURNAL"
                );
            }
            else if (alreadyCollected)
            {
                GameNotificationUI.Instance.ShowMessage(
                    "EVIDENCE ALREADY COLLECTED"
                );
            }
            else
            {
                GameNotificationUI.Instance.ShowMessage(
                    "UNABLE TO ADD EVIDENCE"
                );
            }
        }

        currentEvidence = null;
        CloseInspection();
    }

    public void CloseInspection()
    {
        currentEvidence = null;
        inspectionPanel.SetActive(false);

        ResumePlayerControls();
        ShowGameplayUI();
        RestoreCursor();
    }

    public bool IsOpen
    {
        get { return inspectionPanel.activeSelf; }
    }
}
