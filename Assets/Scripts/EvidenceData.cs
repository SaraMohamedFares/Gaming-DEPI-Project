
using UnityEngine;

public class EvidenceData : MonoBehaviour
{
    [Header("Evidence Information")]

    public string evidenceID;

    public string evidenceName;

    [TextArea(4, 8)]
    public string description;

    public Sprite evidenceImage;
}
