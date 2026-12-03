using UnityEngine;

public class DrawerController : MonoBehaviour
{
    [Header("Lock Settings")]
    [SerializeField] private bool requiresBrassKey = true;

    [Header("Slide Settings")]
    [Tooltip("Local offset from the closed position when fully open (e.g., Z = 0.35 or X = -0.35)")]
    [SerializeField] private Vector3 openLocalOffset = new Vector3(-2f, 0f, 0f);
    [SerializeField] private float slideSpeed = 6f;

    private Vector3 closedLocalPosition;
    private Vector3 targetLocalPosition;

    public bool isOpen;

    private void Awake()
    {
        closedLocalPosition = transform.localPosition;
        targetLocalPosition = closedLocalPosition;
    }

    private void Update()
    {
        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetLocalPosition,
            Time.deltaTime * slideSpeed
        );
    }

    [ContextMenu("Toggle Drawer")]
    public void ToggleDrawer()
    {
        if (requiresBrassKey && !isOpen)
        {
            if (GameManager.Instance == null || !GameManager.Instance.HasBrassKey())
            {
                Debug.Log("Drawer is locked. Requires Brass Key.");
                return;
            }
        }

        isOpen = !isOpen;
        targetLocalPosition = isOpen
            ? closedLocalPosition + openLocalOffset
            : closedLocalPosition;

        if (AudioManager.Instance != null)
        {
            if (isOpen)
                AudioManager.Instance.PlayOpenDrawer();
            else
                AudioManager.Instance.PlayCloseDrawer();
        }
    }
}