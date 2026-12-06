using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[Serializable]
public class SuspectProfile
{
    public string suspectID;
    public string suspectName;
    [TextArea(4, 8)] public string deduction;
    [TextArea(2, 4)] public string motive;
    [TextArea(2, 4)] public string opportunity;
}

public class SuspectSelectionManager : MonoBehaviour
{
    [Header("Corner Trigger Icon (Appears when all clues found)")]
    [SerializeField] private GameObject cornerChooseSuspectButton;

    [Header("Main Suspect Panel")]
    [SerializeField] private GameObject suspectPanel;
    [SerializeField] private GameObject closePanelButton; // Hidden if time ran out

    [Header("Deduction Display Area")]
    [SerializeField] private GameObject deductionContainer;
    [SerializeField] private TextMeshProUGUI selectedNameText;
    [SerializeField] private TextMeshProUGUI deductionText;
    [SerializeField] private TextMeshProUGUI motiveText;
    [SerializeField] private TextMeshProUGUI opportunityText;
    [SerializeField] private Button confirmSubmitButton;

    [Header("Suspect Data")]
    private string killerSuspectID = "MARCUS";
    [SerializeField] private List<SuspectProfile> suspects = new List<SuspectProfile>();

    private SuspectProfile currentSelectedSuspect;
    private bool isForcedByTimeout = false;

    private void Start()
    {
        if (cornerChooseSuspectButton != null)
            cornerChooseSuspectButton.SetActive(false);

        if (suspectPanel != null)
            suspectPanel.SetActive(false);

        if (deductionContainer != null)
            deductionContainer.SetActive(false);

        if (confirmSubmitButton != null)
        {
            confirmSubmitButton.interactable = false;
            confirmSubmitButton.onClick.AddListener(ConfirmAndSubmit);
        }
    }

    // Called by GameManager when either all clues are found OR timer hits 00:00
    public void TriggerSuspectPhase(bool timeRanOut)
    {
        isForcedByTimeout = timeRanOut;

        if (timeRanOut)
        {
            // Open immediately and lock out returning to investigation
            OpenSuspectPanel();
        }
        else
        {
            // Show the corner icon so the player can open it whenever ready
            if (cornerChooseSuspectButton != null)
                cornerChooseSuspectButton.SetActive(true);
        }
    }

    // Hook this to your Corner Icon Button's OnClick()
    public void OpenSuspectPanel()
    {
        if (suspectPanel != null)
            suspectPanel.SetActive(true);

        // Hide the Back/Close button if time ran out so they can't return to the scene
        if (closePanelButton != null)
            closePanelButton.SetActive(!isForcedByTimeout);
    }

    // Hook this to your Panel's Back/Close Button OnClick()
    public void CloseSuspectPanel()
    {
        if (isForcedByTimeout) return;

        if (suspectPanel != null)
            suspectPanel.SetActive(false);
    }

    // Hook each Suspect Button's OnClick() to this (pass index 0, 1, or 2)
    public void SelectSuspectByIndex(int index)
    {
        if (index < 0 || index >= suspects.Count) return;

        currentSelectedSuspect = suspects[index];

        if (deductionContainer != null)
            deductionContainer.SetActive(true);

        if (selectedNameText != null)
            selectedNameText.text = currentSelectedSuspect.suspectName;

        if (deductionText != null)
            deductionText.text = $"<b>Detective's Deduction:</b>\n\"{currentSelectedSuspect.deduction}\"";

        if (motiveText != null)
            motiveText.text = $"<b>Inferred Motive:</b> {currentSelectedSuspect.motive}";

        if (opportunityText != null)
            opportunityText.text = $"<b>Inferred Opportunity:</b> {currentSelectedSuspect.opportunity}";

        if (confirmSubmitButton != null)
            confirmSubmitButton.interactable = true;
    }

    public void ConfirmAndSubmit()
    {
        if (currentSelectedSuspect == null) return;

        bool isCorrect = currentSelectedSuspect.suspectID == killerSuspectID;

        if (suspectPanel != null)
            suspectPanel.SetActive(false);

        if (cornerChooseSuspectButton != null)
            cornerChooseSuspectButton.SetActive(false);

        if (isCorrect)
        {
            Debug.Log($"CASE SOLVED! You arrested the killer: {currentSelectedSuspect.suspectName}");
            // TODO: Show Win / Case Closed screen
        }
        else
        {
            Debug.Log($"WRONG SUSPECT! You arrested {currentSelectedSuspect.suspectName}, but they were innocent.");
            // TODO: Show Lose / Case Failed screen
        }
    }
}