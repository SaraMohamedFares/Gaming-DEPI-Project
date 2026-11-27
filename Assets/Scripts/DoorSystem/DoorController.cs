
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

        if (controller != null)
            controller.enabled = false;

        player.SetPositionAndRotation(
            destination.position,
            destination.rotation
        );

        if (controller != null)
            controller.enabled = true;

        yield return new WaitForSecondsRealtime(0.1f);

        yield return fadeController.FadeIn();

        fadeController.SetBusy(false);
    }
}
