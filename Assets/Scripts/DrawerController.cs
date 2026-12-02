using UnityEngine;

public class DrawerController : MonoBehaviour
{
    [Header("Slide Settings")]
    [Tooltip("Local offset from the closed position when fully open (e.g., Z = 0.35 or X = -0.35)")]
    [SerializeField] private Vector3 openLocalOffset = new Vector3(-2f, 0f, 0f);
    [SerializeField] private float slideSpeed = 6f;

    [Header("Optional Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip openClip;
    [SerializeField] private AudioClip closeClip;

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
        isOpen = !isOpen;
        targetLocalPosition = isOpen
            ? closedLocalPosition + openLocalOffset
            : closedLocalPosition;

        if (audioSource != null)
        {
            AudioClip clip = isOpen ? openClip : closeClip;
            if (clip != null)
                audioSource.PlayOneShot(clip);
        }
    }
}