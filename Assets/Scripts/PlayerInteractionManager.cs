
using TMPro;
using UnityEngine;

public class PlayerInteractionManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject interactButton;
    [SerializeField] private TMP_Text interactButtonLabel;
    [SerializeField] private FadeController fadeController;
    [SerializeField] private ExitConfirmationUI confirmationUI;
    [SerializeField] private InspectionUIController inspectionUI;

    [Header("Detection Settings")]
    [SerializeField] private float detectionDistance = 100f;
    [SerializeField] private LayerMask detectionLayers = ~0;

    private DoorController currentDoor;
    private OutlineController currentOutline;

    private void Start()
    {
        interactButton.SetActive(false);
    }

    private void Update()
    {
        if (fadeController.IsBusy ||
     (confirmationUI != null && confirmationUI.IsOpen) ||
     (inspectionUI != null && inspectionUI.IsOpen))
        {
            ClearCurrentTarget();
            return;
        }

        CheckForInteractable();
    }

    private void CheckForInteractable()
    {
        DoorController detectedDoor = null;
        OutlineController detectedOutline = null;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            detectionDistance,
            detectionLayers,
            QueryTriggerInteraction.Collide))
        {
            detectedDoor =
                hit.collider.GetComponentInParent<DoorController>();

            if (detectedDoor == null)
            {
                detectedOutline =
                    hit.collider.GetComponentInParent<OutlineController>();
            }
        }

        if (detectedDoor != null)
        {
            SetCurrentTarget(detectedDoor, null);
            ShowInteractButton("Open");
        }
        else if (detectedOutline != null)
        {
            SetCurrentTarget(null, detectedOutline);
            ShowInteractButton("Inspect");
        }
        else
        {
            ClearCurrentTarget();
        }
    }

    private void SetCurrentTarget(
        DoorController door,
        OutlineController outline)
    {
        if (currentOutline != outline)
        {
            if (currentOutline != null)
                currentOutline.SetHighlighted(false);

            currentOutline = outline;
        }

        currentDoor = door;

        if (currentOutline != null)
            currentOutline.SetHighlighted(true);
    }

    private void ShowInteractButton(string label)
    {
        if (!interactButton.activeSelf)
            interactButton.SetActive(true);

        interactButtonLabel.text = label;
    }

    private void ClearCurrentTarget()
    {
        currentDoor = null;

        if (currentOutline != null)
        {
            currentOutline.SetHighlighted(false);
            currentOutline = null;
        }

        if (interactButton != null)
            interactButton.SetActive(false);
    }

    public void Interact()
    {
        if (fadeController.IsBusy)
            return;

        if (currentDoor != null)
        {
            DoorController selectedDoor = currentDoor;

            ClearCurrentTarget();

            selectedDoor.Interact(player, fadeController);
        }
        else if (currentOutline != null)
        {
            EvidenceData evidence =
                currentOutline.GetComponent<EvidenceData>();

            if (evidence == null)
            {
                Debug.LogWarning(
                    "No EvidenceData component found on " +
                    currentOutline.name
                );

                return;
            }

            if (inspectionUI != null)
            {
                ClearCurrentTarget();
                inspectionUI.ShowEvidence(evidence);
            }
        }
    }

    private void OnDisable()
    {
        ClearCurrentTarget();
    }
}
