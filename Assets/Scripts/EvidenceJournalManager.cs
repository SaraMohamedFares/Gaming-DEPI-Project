
using System.Collections.Generic;
using UnityEngine;

public class EvidenceJournalManager : MonoBehaviour
{
    private readonly List<EvidenceData> collectedEvidence =
        new List<EvidenceData>();

    private readonly HashSet<string> collectedIDs =
        new HashSet<string>();

    public System.Action<EvidenceData> OnEvidenceAdded;

    public IReadOnlyList<EvidenceData> CollectedEvidence
    {
        get { return collectedEvidence; }
    }

    public bool AddEvidence(EvidenceData evidence)
    {
        if (evidence == null)
            return false;

        if (string.IsNullOrWhiteSpace(evidence.evidenceID))
        {
            Debug.LogWarning(
                "Evidence ID is missing: " + evidence.name
            );

            return false;
        }

        if (collectedIDs.Contains(evidence.evidenceID))
        {
            Debug.Log("Evidence already collected: " +
                      evidence.evidenceName);

            return false;
        }

        collectedIDs.Add(evidence.evidenceID);
        collectedEvidence.Add(evidence);
        OnEvidenceAdded?.Invoke(evidence);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayWriteDown();
        }

        Debug.Log("Evidence added to Journal: " +
                  evidence.evidenceName);
    
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ClueFound(evidence);
        }

        return true;
    }

    public bool HasEvidence(string evidenceID)
    {
        return collectedIDs.Contains(evidenceID);
    }
}
