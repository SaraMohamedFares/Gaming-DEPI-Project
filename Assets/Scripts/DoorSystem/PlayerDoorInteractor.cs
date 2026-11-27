
using UnityEngine;

public class PlayerDoorInteractor : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject interactButton;
    [SerializeField] private FadeController fadeController;
    [SerializeField] private ExitConfirmationUI confirmationUI;

    [Header("Settings")]
    //[SerializeField] private float interactionDistance = 3f;

    private DoorController currentDoor;

    private void Start()
    {
        interactButton.SetActive(false);
    }

    private void Update()
    {
        if (fadeController.IsBusy ||
            (confirmationUI != null && confirmationUI.IsOpen))
        {
            currentDoor = null;
            interactButton.SetActive(false);
            return;
        }

        CheckForDoor();
    }

    private void CheckForDoor()
    {
        currentDoor = null;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            100f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide))
        {
            currentDoor = hit.collider.GetComponentInParent<DoorController>();
        }

        interactButton.SetActive(currentDoor != null);
    }

    public void Interact()
    {
        if (currentDoor == null || fadeController.IsBusy)
            return;

        DoorController selectedDoor = currentDoor;
        currentDoor = null;
        interactButton.SetActive(false);

        selectedDoor.Interact(player, fadeController);
    }
}
