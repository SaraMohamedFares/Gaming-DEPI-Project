
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Timer Settings")]
    [Tooltip("Countdown duration in seconds (300 = 5 minutes)")]
    public float timeRemaining = 300f;

    private bool isGameActive = false;

    [Header("Required Clues / Evidence")]
    [Tooltip("Assign the 5 EvidenceData assets required to win")]
    public List<EvidenceData> requiredEvidence = new List<EvidenceData>();

    private readonly HashSet<string> foundEvidenceIDs =
        new HashSet<string>();

    [Header("UI References")]
    [SerializeField] private SuspectSelectionManager suspectSelectionManager;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI evidenceCounterText;

    private const string BRASS_KEY_ID = "EVIDENCE_004";
    private bool hasBrassKey = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        UpdateEvidenceCounterUI();
    }

    public void StartGame()
    {
        isGameActive = true;

        UpdateTimerUI();
        UpdateEvidenceCounterUI();
    }

    private void Update()
    {
        if (!isGameActive) return;

        if (timeRemaining > 0f)
        {
            timeRemaining -= Time.deltaTime;

            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                UpdateTimerUI();
                GameEnd(true);
                return;
            }

            UpdateTimerUI();
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = GetFormattedTime();
        }
    }

    private void UpdateEvidenceCounterUI()
    {
        if (evidenceCounterText != null)
        {
            evidenceCounterText.text =
                foundEvidenceIDs.Count + " / " + requiredEvidence.Count;
        }
    }

    public void ClueFound(EvidenceData evidence)
    {
        if (evidence == null) return;

        ClueFound(evidence.evidenceID);
    }

    public void ClueFound(string evidenceID)
    {
        if (!isGameActive || string.IsNullOrWhiteSpace(evidenceID))
            return;

        bool isRequired = requiredEvidence.Exists(
            e => e != null && e.evidenceID == evidenceID
        );

        if (!isRequired)
        {
            Debug.LogWarning(
                $"Clue '{evidenceID}' is NOT in GameManager's Required Evidence list!"
            );
            return;
        }

        if (foundEvidenceIDs.Contains(evidenceID))
            return;

        foundEvidenceIDs.Add(evidenceID);

        UpdateEvidenceCounterUI();

        if (evidenceID == BRASS_KEY_ID)
        {
            hasBrassKey = true;
        }

        if (foundEvidenceIDs.Count >= requiredEvidence.Count)
        {
            GameEnd(false);
        }
    }

    public bool HasBrassKey()
    {
        return hasBrassKey;
    }

    public int GetFoundEvidenceCount()
    {
        return foundEvidenceIDs.Count;
    }

    public int GetRequiredEvidenceCount()
    {
        return requiredEvidence.Count;
    }

    private void GameEnd(bool timeRanOut)
    {
        if (!isGameActive) return;

        isGameActive = false;

        if (suspectSelectionManager != null)
        {
            suspectSelectionManager.TriggerSuspectPhase(timeRanOut);
        }
        else
        {
            Debug.LogError(
                "SuspectSelectionManager is NOT assigned on GameManager in the Inspector!"
            );
        }
    }

    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);

        return $"{minutes:00}:{seconds:00}";
    }
}
