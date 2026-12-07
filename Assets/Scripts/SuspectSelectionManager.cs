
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

    [TextArea(4, 8)]
    public string deduction;

    [TextArea(2, 4)]
    public string motive;

    [TextArea(2, 4)]
    public string opportunity;
}

public class SuspectSelectionManager : MonoBehaviour
{
    [Header("Pause Manager")]
    [SerializeField] private PauseManager pauseManager;

    [Header("Corner Trigger Icon")]
    [SerializeField] private GameObject cornerChooseSuspectButton;

    [Header("Main Suspect Panel")]
    [SerializeField] private GameObject suspectPanel;
    [SerializeField] private GameObject closePanelButton;

    [Header("Suspect Details Panel")]
    [SerializeField] private GameObject suspectDataPanel;
    [SerializeField] private GameObject closeDetailsButton;

    [Header("Deduction Display Area")]
    [SerializeField] private GameObject deductionContainer;
    [SerializeField] private TextMeshProUGUI selectedNameText;
    [SerializeField] private TextMeshProUGUI deductionText;
    [SerializeField] private TextMeshProUGUI motiveText;
    [SerializeField] private TextMeshProUGUI opportunityText;
    [SerializeField] private Button confirmSubmitButton;

    [Header("Result Screen")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TextMeshProUGUI resultTitle;
    [SerializeField] private TextMeshProUGUI resultMessage;

    [Header("Suspect Data")]
    [SerializeField] private string killerSuspectID = "MARCUS";
    [SerializeField]
    private List<SuspectProfile> suspects =
        new List<SuspectProfile>();

    private SuspectProfile currentSelectedSuspect;

    private bool isForcedByTimeout = false;
    private bool isSuspectPhaseUnlocked = false;
    private bool hasSubmitted = false;

    private void Start()
    {
        if (cornerChooseSuspectButton != null)
            cornerChooseSuspectButton.SetActive(false);

        if (suspectPanel != null)
            suspectPanel.SetActive(false);

        if (suspectDataPanel != null)
            suspectDataPanel.SetActive(false);

        if (deductionContainer != null)
            deductionContainer.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(false);

        // Main panel close button
        if (closePanelButton != null)
        {
            Button button = closePanelButton.GetComponent<Button>();

            if (button != null)
            {
                button.onClick.RemoveListener(CloseSuspectPanel);
                button.onClick.AddListener(CloseSuspectPanel);
            }
        }

        // Details panel close button
        if (closeDetailsButton != null)
        {
            Button button = closeDetailsButton.GetComponent<Button>();

            if (button != null)
            {
                button.onClick.RemoveListener(CloseSuspectDataPanel);
                button.onClick.AddListener(CloseSuspectDataPanel);
            }
        }

        // Confirm button
        if (confirmSubmitButton != null)
        {
            confirmSubmitButton.interactable = false;
            confirmSubmitButton.onClick.RemoveListener(ConfirmAndSubmit);
            confirmSubmitButton.onClick.AddListener(ConfirmAndSubmit);
        }
    }

    public void TriggerSuspectPhase(bool timeRanOut)
    {
        isForcedByTimeout = timeRanOut;
        isSuspectPhaseUnlocked = true;

        if (timeRanOut)
        {
            OpenSuspectPanel();
        }
        else if (cornerChooseSuspectButton != null)
        {
            cornerChooseSuspectButton.SetActive(true);
        }
    }

    public void OpenSuspectPanel()
    {
        if (hasSubmitted || suspectPanel == null)
            return;

        if (pauseManager != null)
            pauseManager.PauseForSuspectSelection();

        suspectPanel.SetActive(true);

        if (suspectDataPanel != null)
            suspectDataPanel.SetActive(false);

        if (deductionContainer != null)
            deductionContainer.SetActive(false);

        if (cornerChooseSuspectButton != null)
            cornerChooseSuspectButton.SetActive(false);

        if (closePanelButton != null)
            closePanelButton.SetActive(!isForcedByTimeout);
    }

    // Closes the entire suspect selection screen
    public void CloseSuspectPanel()
    {
        if (isForcedByTimeout || hasSubmitted)
            return;

        if (suspectDataPanel != null)
            suspectDataPanel.SetActive(false);

        if (deductionContainer != null)
            deductionContainer.SetActive(false);

        if (suspectPanel != null)
            suspectPanel.SetActive(false);

        currentSelectedSuspect = null;

        if (confirmSubmitButton != null)
            confirmSubmitButton.interactable = false;

        if (cornerChooseSuspectButton != null && isSuspectPhaseUnlocked)
            cornerChooseSuspectButton.SetActive(true);

        if (pauseManager != null)
            pauseManager.ResumeFromSuspectSelection();
    }

    // Closes only the suspect details screen
    public void CloseSuspectDataPanel()
    {
        if (hasSubmitted)
            return;

        if (suspectDataPanel != null)
            suspectDataPanel.SetActive(false);

        if (deductionContainer != null)
            deductionContainer.SetActive(false);

        currentSelectedSuspect = null;

        if (confirmSubmitButton != null)
            confirmSubmitButton.interactable = false;
    }

    public void SelectSuspectByIndex(int index)
    {
        if (hasSubmitted || index < 0 || index >= suspects.Count)
            return;

        currentSelectedSuspect = suspects[index];

        if (suspectDataPanel != null)
            suspectDataPanel.SetActive(true);

        if (deductionContainer != null)
            deductionContainer.SetActive(true);

        if (selectedNameText != null)
            selectedNameText.text = currentSelectedSuspect.suspectName;

        if (deductionText != null)
        {
            deductionText.text =
                $"<b>Detective's Deduction:</b>\n{currentSelectedSuspect.deduction}";
        }

        if (motiveText != null)
        {
            motiveText.text =
                $"<b>Inferred Motive:</b>\n{currentSelectedSuspect.motive}";
        }

        if (opportunityText != null)
        {
            opportunityText.text =
                $"<b>Inferred Opportunity:</b>\n{currentSelectedSuspect.opportunity}";
        }

        if (confirmSubmitButton != null)
            confirmSubmitButton.interactable = true;
    }

    public void ConfirmAndSubmit()
    {
        if (currentSelectedSuspect == null || hasSubmitted)
            return;

        hasSubmitted = true;

        bool isCorrect =
            currentSelectedSuspect.suspectID == killerSuspectID;

        if (suspectPanel != null)
            suspectPanel.SetActive(false);

        if (suspectDataPanel != null)
            suspectDataPanel.SetActive(false);

        if (cornerChooseSuspectButton != null)
            cornerChooseSuspectButton.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(true);

        if (isCorrect)
        {
            ShowResult(
                "CASE SOLVED",
                $"Correct accusation!\n\n{currentSelectedSuspect.suspectName} was the killer.\n\nYour investigation is complete. Justice has been served."
            );
        }
        else
        {
            ShowResult(
                "CASE FAILED",
                $"Wrong accusation!\n\n{currentSelectedSuspect.suspectName} was innocent.\n\nThe real killer escaped. Your investigation failed."
            );
        }
    }

    private void ShowResult(string title, string message)
    {
        if (resultTitle != null)
            resultTitle.text = title;

        if (resultMessage != null)
            resultMessage.text = message;
    }
}
