using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Scene Names (Must match Build Settings)")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string firstLevelSceneName = "Level1";

    [Header("Scene UI (Assign in each scene's AudioManager)")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Button resetButton;

    [Header("Background Music")]
    [SerializeField] private AudioClip mainMenuBgmClip;
    [SerializeField] private AudioClip firstLevelBgmClip;
    [SerializeField] private bool playBgmOnSceneLoad = true;

    [Header("Default Volumes")]
    [Range(0f, 1f)][SerializeField] private float mainMenuBgmVolume = 0.8f;
    [Range(0f, 1f)][SerializeField] private float firstLevelBgmVolume = 0.8f;
    [Range(0f, 1f)][SerializeField] private float mainMenuSfxVolume = 1.0f;
    [Range(0f, 1f)][SerializeField] private float firstLevelSfxVolume = 1.0f;
    [Range(0f, 1f)][SerializeField] private float duckMultiplier = 0.3f;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip pickupClip;
    [SerializeField] private AudioClip writeDownClip;
    [SerializeField] private AudioClip openDrawerClip;
    [SerializeField] private AudioClip closeDrawerClip;
    [SerializeField] private AudioClip openDoorClip;

    private const string MENU_BGM_KEY = "MainMenuBgmVolume";
    private const string LEVEL_BGM_KEY = "FirstLevelBgmVolume";
    private const string MENU_SFX_KEY = "MainMenuSfxVolume";
    private const string LEVEL_SFX_KEY = "FirstLevelSfxVolume";

    // Stores original Inspector values so Reset knows what to restore
    private float defaultMainMenuBgm;
    private float defaultFirstLevelBgm;
    private float defaultMainMenuSfx;
    private float defaultFirstLevelSfx;

    private float currentTargetBgmVolume;
    private float currentTargetSfxVolume;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // Hand over this scene's UI references to the surviving AudioManager before destroying
            Instance.BindUI(bgmSlider, sfxSlider, resetButton);
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Cache Inspector defaults before loading saved PlayerPrefs
        defaultMainMenuBgm = mainMenuBgmVolume;
        defaultFirstLevelBgm = firstLevelBgmVolume;
        defaultMainMenuSfx = mainMenuSfxVolume;
        defaultFirstLevelSfx = firstLevelSfxVolume;

        // Load saved slider values (falls back to Inspector defaults)
        mainMenuBgmVolume = PlayerPrefs.GetFloat(MENU_BGM_KEY, defaultMainMenuBgm);
        firstLevelBgmVolume = PlayerPrefs.GetFloat(LEVEL_BGM_KEY, defaultFirstLevelBgm);
        mainMenuSfxVolume = PlayerPrefs.GetFloat(MENU_SFX_KEY, defaultMainMenuSfx);
        firstLevelSfxVolume = PlayerPrefs.GetFloat(LEVEL_SFX_KEY, defaultFirstLevelSfx);
    }

    private void Start()
    {
        if (Instance == this)
            BindUI(bgmSlider, sfxSlider, resetButton);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Update()
    {
        if (bgmSource == null || sfxSource == null) return;

        bool shouldDuck = sfxSource.isPlaying && currentTargetSfxVolume > 0.01f;
        bgmSource.volume = shouldDuck
            ? currentTargetBgmVolume * duckMultiplier
            : currentTargetBgmVolume;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == mainMenuSceneName)
        {
            currentTargetBgmVolume = mainMenuBgmVolume;
            currentTargetSfxVolume = mainMenuSfxVolume;

            if (playBgmOnSceneLoad)
                PlayBGM(mainMenuBgmClip);
        }
        else if (scene.name == firstLevelSceneName)
        {
            currentTargetBgmVolume = firstLevelBgmVolume;
            currentTargetSfxVolume = firstLevelSfxVolume;

            if (playBgmOnSceneLoad)
                PlayBGM(firstLevelBgmClip);
        }
    }

    public void BindUI(Slider newBgmSlider, Slider newSfxSlider, Button newResetButton)
    {
        string activeScene = SceneManager.GetActiveScene().name;
        bool isMenu = activeScene == mainMenuSceneName;

        if (newBgmSlider != null)
        {
            bgmSlider = newBgmSlider;
            bgmSlider.minValue = 0f;
            bgmSlider.maxValue = 1f;
            bgmSlider.SetValueWithoutNotify(isMenu ? mainMenuBgmVolume : firstLevelBgmVolume);
            bgmSlider.onValueChanged.RemoveAllListeners();
            bgmSlider.onValueChanged.AddListener(isMenu ? SetMainMenuBgmVolume : SetFirstLevelBgmVolume);
        }

        if (newSfxSlider != null)
        {
            sfxSlider = newSfxSlider;
            sfxSlider.minValue = 0f;
            sfxSlider.maxValue = 1f;
            sfxSlider.SetValueWithoutNotify(isMenu ? mainMenuSfxVolume : firstLevelSfxVolume);
            sfxSlider.onValueChanged.RemoveAllListeners();
            sfxSlider.onValueChanged.AddListener(isMenu ? SetMainMenuSfxVolume : SetFirstLevelSfxVolume);
        }

        if (newResetButton != null)
        {
            resetButton = newResetButton;
            resetButton.onClick.RemoveAllListeners();
            resetButton.onClick.AddListener(ResetCurrentSceneVolumes);
        }
    }

    public void ResetCurrentSceneVolumes()
    {
        string activeScene = SceneManager.GetActiveScene().name;

        if (activeScene == mainMenuSceneName)
        {
            SetMainMenuBgmVolume(defaultMainMenuBgm);
            SetMainMenuSfxVolume(defaultMainMenuSfx);

            if (bgmSlider != null) bgmSlider.SetValueWithoutNotify(defaultMainMenuBgm);
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(defaultMainMenuSfx);
        }
        else if (activeScene == firstLevelSceneName)
        {
            SetFirstLevelBgmVolume(defaultFirstLevelBgm);
            SetFirstLevelSfxVolume(defaultFirstLevelSfx);

            if (bgmSlider != null) bgmSlider.SetValueWithoutNotify(defaultFirstLevelBgm);
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(defaultFirstLevelSfx);
        }
    }

    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource == null || clip == null) return;

        if (bgmSource.isPlaying && bgmSource.clip == clip) return;

        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.volume = currentTargetBgmVolume;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        if (bgmSource != null)
            bgmSource.Stop();
    }

    // --- BGM Slider Setters ---

    public void SetMainMenuBgmVolume(float volume)
    {
        mainMenuBgmVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(MENU_BGM_KEY, mainMenuBgmVolume);

        if (SceneManager.GetActiveScene().name == mainMenuSceneName)
            currentTargetBgmVolume = mainMenuBgmVolume;
    }

    public void SetFirstLevelBgmVolume(float volume)
    {
        firstLevelBgmVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(LEVEL_BGM_KEY, firstLevelBgmVolume);

        if (SceneManager.GetActiveScene().name == firstLevelSceneName)
            currentTargetBgmVolume = firstLevelBgmVolume;
    }

    // --- SFX Slider Setters ---

    public void SetMainMenuSfxVolume(float volume)
    {
        mainMenuSfxVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(MENU_SFX_KEY, mainMenuSfxVolume);

        if (SceneManager.GetActiveScene().name == mainMenuSceneName)
            currentTargetSfxVolume = mainMenuSfxVolume;
    }

    public void SetFirstLevelSfxVolume(float volume)
    {
        firstLevelSfxVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(LEVEL_SFX_KEY, firstLevelSfxVolume);

        if (SceneManager.GetActiveScene().name == firstLevelSceneName)
            currentTargetSfxVolume = firstLevelSfxVolume;
    }

    // --- Sound Effects ---

    public void PlayPickup() => PlaySFX(pickupClip);
    public void PlayWriteDown() => PlaySFX(writeDownClip);
    public void PlayOpenDrawer() => PlaySFX(openDrawerClip);
    public void PlayCloseDrawer() => PlaySFX(closeDrawerClip);
    public void PlayOpenDoor() => PlaySFX(openDoorClip);

    private void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, currentTargetSfxVolume * volumeScale);
        }
    }
}