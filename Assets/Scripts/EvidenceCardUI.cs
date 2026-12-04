
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;

public class EvidenceCardUI : MonoBehaviour
{
    [Header("Card References")]
    [SerializeField] private Image evidenceImage;
    [SerializeField] private TMP_Text evidenceName;
    [SerializeField] private Button cardButton;

    private EvidenceData currentEvidence;

    public void Setup(EvidenceData evidence, Action<EvidenceData> onClicked)
    {
        if (evidence == null) return;

        currentEvidence = evidence;

        evidenceName.text = evidence.evidenceName;

        evidenceImage.sprite = evidence.evidenceImage;
        evidenceImage.preserveAspect = true;

        cardButton.onClick.RemoveAllListeners();
        cardButton.onClick.AddListener(() =>
        {
            onClicked?.Invoke(currentEvidence);
        });
    }
}
