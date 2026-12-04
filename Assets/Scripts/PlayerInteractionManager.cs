
using UnityEngine;
using UnityEngine.UI;

public class PlayerInteractionManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject interactButton;
    [SerializeField] private FadeController fadeController;
    [SerializeField] private ExitConfirmationUI confirmationUI;
    [SerializeField] private InspectionUIController inspectionUI;

    [Header("Button Sprites")]
    [SerializeField] private Sprite openSprite;
    [SerializeField] private Sprite inspectSprite;

    [Header("Detection Settings")]
    [SerializeField] private float detectionDistance = 100f;
    [SerializeField] private LayerMask detectionLayers = ~0;

    private DoorController currentDoor;
    private OutlineController currentOutline;
    private DrawerController currentDrawer;

    private Image interactButtonImage;

    private void Start()
    {
        interactButton.SetActive(false);
        interactButtonImage = interactButton.GetComponent<Image>();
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
        DrawerController detectedDrawer = null;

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
            detectedDoor = hit.collider.GetComponentInParent<DoorController>();
            detectedOutline = hit.collider.GetComponentInParent<OutlineController>();
            detectedDrawer = hit.collider.GetComponentInParent<DrawerController>();
        }

        if (detectedDoor != null)
        {
            SetCurrentTarget(detectedDoor, null, null);
            ShowInteractButton(openSprite);
        }
        else if (detectedOutline != null)
        {
            SetCurrentTarget(null, detectedOutline, null);
            ShowInteractButton(inspectSprite);
        }
        else if (detectedDrawer != null)
        {
            SetCurrentTarget(null, null, detectedDrawer);
            ShowInteractButton(openSprite);
        }
        else
        {
            ClearCurrentTarget();
        }
    }

    private void SetCurrentTarget(
        DoorController door,
        OutlineController outline,
        DrawerController drawer)
    {
        if (currentOutline != outline)
        {
            if (currentOutline != null)
                currentOutline.SetHighlighted(false);

            currentOutline = outline;
        }

        currentDoor = door;
        currentDrawer = drawer;

        if (currentOutline != null)
            currentOutline.SetHighlighted(true);
    }

    private void ShowInteractButton(Sprite sprite)
    {
        if (!interactButton.activeSelf)
            interactButton.SetActive(true);

        interactButtonImage.sprite = sprite;
    }

    private void ClearCurrentTarget()
    {
        currentDoor = null;
        currentDrawer = null;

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
            EvidenceData evidence = currentOutline.GetComponent<EvidenceData>();

            if (evidence == null)
            {
                Debug.LogWarning(
                    "No EvidenceData component found on " + currentOutline.name
                );
                return;
            }

            if (inspectionUI != null)
            {
                ClearCurrentTarget();
                inspectionUI.ShowEvidence(evidence);
            }
        }
        else if (currentDrawer != null)
        {
            currentDrawer.ToggleDrawer();
        }
    }

    private void OnDisable()
    {
        ClearCurrentTarget();
    }
}
