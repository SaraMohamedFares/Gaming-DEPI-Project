
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class JournalUIController : MonoBehaviour
{
    [Header("Journal")]
    [SerializeField] private GameObject journalPanel;
    [SerializeField] private Button journalButton;
    [SerializeField] private Button closeButton;

    [Header("Evidence Cards")]
    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject evidenceCardPrefab;

    [Header("Evidence Details")]
    [SerializeField] private GameObject evidenceDetailsPanel;
    [SerializeField] private Image detailImage;
    [SerializeField] private TMP_Text detailName;
    [SerializeField] private TMP_Text detailDescription;
    [SerializeField] private Button backToJournal;

    [Header("Manager")]
    [SerializeField] private EvidenceJournalManager journalManager;

    private void Awake()
    {
        journalButton.onClick.AddListener(OpenJournal);
        closeButton.onClick.AddListener(CloseJournal);
        backToJournal.onClick.AddListener(CloseDetails);
    }

    private void Start()
    {
        journalPanel.SetActive(false);
        evidenceDetailsPanel.SetActive(false);

        RefreshJournal();
    }

    private void OnEnable()
    {
        if (journalManager != null)
            journalManager.OnEvidenceAdded += CreateEvidenceCard;
    }

    private void OnDisable()
    {
        if (journalManager != null)
            journalManager.OnEvidenceAdded -= CreateEvidenceCard;
    }

    public void OpenJournal()
    {
        journalPanel.SetActive(true);
        evidenceDetailsPanel.SetActive(false);
    }

    public void CloseJournal()
    {
        evidenceDetailsPanel.SetActive(false);
        journalPanel.SetActive(false);
    }

    private void CloseDetails()
    {
        evidenceDetailsPanel.SetActive(false);
    }

    private void RefreshJournal()
    {
        if (journalManager == null) return;

        foreach (Transform child in contentParent)
            Destroy(child.gameObject);

        foreach (EvidenceData evidence in journalManager.CollectedEvidence)
            CreateEvidenceCard(evidence);
    }

    private void CreateEvidenceCard(EvidenceData evidence)
    {
        if (evidence == null) return;

        GameObject card = Instantiate(
            evidenceCardPrefab,
            contentParent
        );

        EvidenceCardUI cardUI = card.GetComponent<EvidenceCardUI>();

        if (cardUI != null)
            cardUI.Setup(evidence, ShowEvidenceDetails);
        else
            Debug.LogError("EvidenceCardUI component is missing from EvidenceCard Prefab!");
    }

    private void ShowEvidenceDetails(EvidenceData evidence)
    {
        if (evidence == null) return;

        detailImage.sprite = evidence.evidenceImage;
        detailImage.preserveAspect = true;

        detailName.text = evidence.evidenceName;
        detailDescription.text = evidence.description;

        evidenceDetailsPanel.SetActive(true);
    }
}
