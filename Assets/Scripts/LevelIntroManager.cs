using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class LevelIntroManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject introPanel;
    [SerializeField] private TextMeshProUGUI screenText;
    [SerializeField] private TextMeshProUGUI progressHintText; // Optional: "Tap to continue (1/7)"

    [Header("Intro Screens (Supports TMP Rich Text & <sprite=0>)")]
    [TextArea(4, 10)]
    [SerializeField] private List<string> screens = new List<string>();

    [Header("Events")]
    [SerializeField] private UnityEvent onIntroFinished;

    private int currentIndex = 0;
    private bool isShowingIntro = false;

    private void Start()
    {
        if (screens == null || screens.Count == 0)
        {
            FinishIntro();
            return;
        }

        StartIntro();
    }

    private void Update()
    {
        if (!isShowingIntro) return;

        if (Input.GetMouseButtonDown(0))
        {
            ShowNextScreen();
        }
    }

    private void StartIntro()
    {
        isShowingIntro = true;
        currentIndex = 0;

        if (introPanel != null)
            introPanel.SetActive(true);

        UpdateScreen();
    }

    private void ShowNextScreen()
    {
        currentIndex++;

        if (currentIndex < screens.Count)
        {
            UpdateScreen();
        }
        else
        {
            FinishIntro();
        }
    }

    private void UpdateScreen()
    {
        if (screenText != null)
            screenText.text = screens[currentIndex];

        if (progressHintText != null)
        {
            string action = (currentIndex == screens.Count - 1) ? "Tap to start case" : "Tap to continue";
            progressHintText.text = $"{action} ({currentIndex + 1}/{screens.Count})";
        }
    }

    private void FinishIntro()
    {
        isShowingIntro = false;

        if (introPanel != null)
            introPanel.SetActive(false);

        onIntroFinished?.Invoke();
    }
}