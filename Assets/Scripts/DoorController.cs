
using FirstPersonMobileTools.DynamicFirstPerson;
using System.Collections;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    public enum DoorType
    {
        RoomDoor,
        ExitDoor
    }

    [Header("Door Type")]
    [SerializeField] private DoorType doorType;

    [Header("Room Destination")]
    [SerializeField] private Transform destination;

    [Header("Exit Confirmation")]
    [SerializeField] private ExitConfirmationUI confirmationUI;

    public void Interact(
        Transform player,
        FadeController fadeController)
    {
        if (doorType == DoorType.RoomDoor)
        {
            if (destination == null || fadeController == null)
                return;
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayOpenDoor();
            }
            StartCoroutine(
                TeleportWithFade(player, fadeController)
            );
        }
        else
        {
            if (confirmationUI != null)
                confirmationUI.Show();
        }
    }

    private IEnumerator TeleportWithFade(
    Transform player,
    FadeController fadeController)
    {
        if (fadeController.IsBusy)
            yield break;

        fadeController.SetBusy(true);

        yield return fadeController.FadeOut();

        CharacterController controller =
            player.GetComponent<CharacterController>();

        MovementController movement =
            player.GetComponent<MovementController>();

        if (movement != null)
            movement.enabled = false;

        if (controller != null)
            controller.enabled = false;

        Vector3 safePos = destination.position + Vector3.up * 0.05f;
        player.SetPositionAndRotation(safePos, destination.rotation);
        Physics.SyncTransforms();

        yield return new WaitForSecondsRealtime(0.1f);

        if (controller != null)
            controller.enabled = true;

        if (movement != null)
        {
            movement.ResetMovement();
            movement.enabled = true;
        }

        yield return fadeController.FadeIn();

        fadeController.SetBusy(false);
    }
}
