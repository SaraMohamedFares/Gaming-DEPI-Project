
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LevelIntroManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject introPanel;
    [SerializeField] private TextMeshProUGUI screenText;
    [SerializeField] private TextMeshProUGUI progressHintText;
    [SerializeField] private Animator storyAnimator;
    [SerializeField] private CanvasGroup introCanvasGroup;

    [Header("Fade Settings")]
    [SerializeField] private float fadeOutDuration = 1f;

    [Header("Intro Screens")]
    [TextArea(4, 10)]
    [SerializeField] private List<string> screens = new List<string>();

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

        if (introCanvasGroup != null)
        {
            introCanvasGroup.alpha = 1f;
            introCanvasGroup.interactable = true;
            introCanvasGroup.blocksRaycasts = true;
        }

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
            string action = (currentIndex == screens.Count - 1)
                ? "Tap to start case"
                : "Tap to continue";

            progressHintText.text =
                $"{action} ({currentIndex + 1}/{screens.Count})";
        }

        if (storyAnimator != null)
        {
            storyAnimator.Play("StoryFadeIn", 0, 0f);
        }
    }

    private void FinishIntro()
    {
        isShowingIntro = false;
        StartCoroutine(FadeOutIntro());
    }

    private IEnumerator FadeOutIntro()
    {
        if (introCanvasGroup != null)
        {
            introCanvasGroup.interactable = false;
            introCanvasGroup.blocksRaycasts = false;

            float elapsed = 0f;

            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.deltaTime;

                introCanvasGroup.alpha =
                    Mathf.Lerp(1f, 0f, elapsed / fadeOutDuration);

                yield return null;
            }

            introCanvasGroup.alpha = 0f;
        }

        if (introPanel != null)
            introPanel.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
    }
}
