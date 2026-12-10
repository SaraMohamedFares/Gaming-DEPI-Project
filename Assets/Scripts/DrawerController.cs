
using UnityEngine;

public class DrawerController : MonoBehaviour
{
    [Header("Lock Settings")]
    [SerializeField] private bool requiresBrassKey = true;

    [Header("Slide Settings")]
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
            if (GameManager.Instance == null ||
                !GameManager.Instance.HasBrassKey())
            {
                if (GameNotificationUI.Instance != null)
                {
                    GameNotificationUI.Instance.ShowMessage(
                        "DRAWER LOCKED - BRASS KEY REQUIRED"
                    );
                }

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
