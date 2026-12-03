using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Timer Settings")]
    [Tooltip("Countdown duration in seconds (300 = 5 minutes)")]
    public float timeRemaining = 300f;
    private bool isGameActive = false;

    [Header("Required Clues / Evidence")]
    [Tooltip("Assign the 5 EvidenceData assets required to win")]

    [Header("UI References")]
    [SerializeField] private SuspectSelectionManager suspectSelectionManager;
    public List<EvidenceData> requiredEvidence = new List<EvidenceData>();
    private readonly HashSet<string> foundEvidenceIDs = new HashSet<string>();

    private const string BRASS_KEY_ID = "EVIDENCE_004";
    private bool hasBrassKey = false;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void StartGame()
    {
        isGameActive = true;
        Debug.Log("active");
    }

    void Update()
    {
        if (!isGameActive) return;

        if (timeRemaining > 0f)
        {
            timeRemaining -= Time.deltaTime;

            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                GameEnd(true);
            }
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

        bool isRequired = requiredEvidence.Exists(e => e != null && e.evidenceID == evidenceID);
        if (!isRequired)
        {
            Debug.LogWarning($"Clue '{evidenceID}' is NOT in GameManager's Required Evidence list!");
            return;
        }
        if (foundEvidenceIDs.Contains(evidenceID))
            return;
        foundEvidenceIDs.Add(evidenceID);
        Debug.Log($"Clue '{evidenceID}' found! ({foundEvidenceIDs.Count}/{requiredEvidence.Count})");

        if (evidenceID == BRASS_KEY_ID)
        {
            hasBrassKey = true;
            Debug.Log("Brass Key obtained!");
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
    private void GameEnd(bool timeRanOut)
    {
        if (!isGameActive) return;

        isGameActive = false;
        Debug.Log(timeRanOut ? "Time ran out! Forcing suspect choice." : "All clues found! Suspect choice unlocked.");

        if (suspectSelectionManager != null)
        {
            suspectSelectionManager.TriggerSuspectPhase(timeRanOut);
        }
        else
        {
            Debug.LogError("SuspectSelectionManager is NOT assigned on GameManager in the Inspector!");
        }
    }

    //call in UI manager
    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        return $"{minutes:00}:{seconds:00}";
    }
}