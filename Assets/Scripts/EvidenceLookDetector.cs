
using UnityEngine;

public class EvidenceLookDetector : MonoBehaviour
{
    [Header("Detection Settings")]

    [SerializeField] private Camera playerCamera;

    [SerializeField] private float detectionDistance = 100f;

    [SerializeField] private LayerMask detectionLayers = ~0;

    private OutlineController currentOutline;


    private void Update()
    {
        CheckForEvidence();
    }


    private void CheckForEvidence()
    {
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        OutlineController detectedOutline = null;

        if (Physics.Raycast(
    ray,
    out RaycastHit hit,
    detectionDistance,
    detectionLayers,
    QueryTriggerInteraction.Ignore))
        {
            detectedOutline =
                hit.collider.GetComponentInParent<OutlineController>();
        }

        if (detectedOutline == currentOutline)
            return;

        if (currentOutline != null)
        {
            currentOutline.SetHighlighted(false);
        }

        currentOutline = detectedOutline;

        if (currentOutline != null)
        {
            currentOutline.SetHighlighted(true);
        }
    }


    private void OnDisable()
    {
        if (currentOutline != null)
        {
            currentOutline.SetHighlighted(false);
            currentOutline = null;
        }
    }
}
