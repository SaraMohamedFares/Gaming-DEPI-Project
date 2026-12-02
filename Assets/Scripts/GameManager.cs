using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Timer Settings")]
    [Tooltip("Countdown duration in seconds (600 = 10 minutes)")]
    public float timeRemaining = 600f;
    private bool isGameActive = false;

    [Header("Required Clues / Evidence")]
    [Tooltip("Assign the 5 EvidenceData assets required to win")]
    public List<EvidenceData> requiredEvidence = new List<EvidenceData>();
    private readonly HashSet<string> foundEvidenceIDs = new HashSet<string>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        isGameActive = true;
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
                GameEnd(); // Time ran out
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
        if (!isRequired || foundEvidenceIDs.Contains(evidenceID))
            return;

        foundEvidenceIDs.Add(evidenceID);
        Debug.Log($"Clue '{evidenceID}' found! ({foundEvidenceIDs.Count}/{requiredEvidence.Count})");

        if (foundEvidenceIDs.Count >= requiredEvidence.Count)
        {
            GameEnd();
        }
    }

    private void GameEnd()
    {
        if (!isGameActive) return;

        isGameActive = false;

        Debug.Log("Game End");
        
        //choose suspect
    }

    //call in UI manager
    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        return $"{minutes:00}:{seconds:00}";
    }
}