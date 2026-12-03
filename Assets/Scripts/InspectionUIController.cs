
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
    [SerializeField] private GameObject[] hudToHide;

    private EvidenceData currentEvidence;

    private Behaviour[] playerControls;
    private bool[] previousControlsState;
    private bool[] previousHudState;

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
        if(AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPickup();
        }
        if (evidence == null || inspectionPanel.activeSelf)
            return;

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
        previousHudState = new bool[hudToHide.Length];

        for (int i = 0; i < hudToHide.Length; i++)
        {
            if (hudToHide[i] == null)
                continue;

            previousHudState[i] = hudToHide[i].activeSelf;
            hudToHide[i].SetActive(false);
        }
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
        if (previousControlsState == null)
            return;

        for (int i = 0; i < playerControls.Length; i++)
        {
            if (playerControls[i] != null)
                playerControls[i].enabled = previousControlsState[i];
        }
    }

    private void ShowGameplayUI()
    {
        if (previousHudState == null)
            return;

        for (int i = 0; i < hudToHide.Length; i++)
        {
            if (hudToHide[i] != null)
                hudToHide[i].SetActive(previousHudState[i]);
        }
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

        journalManager.AddEvidence(currentEvidence);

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
