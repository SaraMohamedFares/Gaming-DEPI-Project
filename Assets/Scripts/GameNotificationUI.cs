
using System.Collections;
using TMPro;
using UnityEngine;

public class GameNotificationUI : MonoBehaviour
{
    public static GameNotificationUI Instance { get; private set; }

    [Header("Notification UI")]
    [SerializeField] private GameObject notificationPanel;
    [SerializeField] private TextMeshProUGUI notificationText;

    [Header("Settings")]
    [SerializeField] private float displayDuration = 2.5f;

    private Coroutine notificationCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (notificationPanel != null)
            notificationPanel.SetActive(false);
    }

    public void ShowMessage(string message)
    {
        if (notificationPanel == null || notificationText == null)
        {
            Debug.LogWarning("Notification UI references are missing!");
            return;
        }

        if (notificationCoroutine != null)
            StopCoroutine(notificationCoroutine);

        notificationPanel.SetActive(true);
        notificationText.text = message;

        notificationCoroutine = StartCoroutine(HideNotification());
    }

    private IEnumerator HideNotification()
    {
        yield return new WaitForSeconds(displayDuration);

        notificationPanel.SetActive(false);
        notificationCoroutine = null;
    }
}
