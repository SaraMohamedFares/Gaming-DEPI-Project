using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Background Music")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] private bool playBgmOnSceneLoad = true;
    [Range(0f, 1f)][SerializeField] private float normalBgmVolume = 0.8f;
    [Range(0f, 1f)][SerializeField] private float loweredBgmVolume = 0.25f;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip pickupClip;
    [SerializeField] private AudioClip writeDownClip;
    [SerializeField] private AudioClip openDrawerClip;
    [SerializeField] private AudioClip closeDrawerClip;
    [SerializeField] private AudioClip openDoorClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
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

        bgmSource.volume = sfxSource.isPlaying ? loweredBgmVolume : normalBgmVolume;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (playBgmOnSceneLoad && bgmClip != null)
        {
            if (bgmSource != null && bgmSource.isPlaying && bgmSource.clip == bgmClip)
                return;

            PlayBGM(bgmClip);
        }
    }

    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource == null || clip == null) return;

        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.volume = normalBgmVolume;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        if (bgmSource != null)
            bgmSource.Stop();
    }

    public void PlayPickup() => PlaySFX(pickupClip);
    public void PlayWriteDown() => PlaySFX(writeDownClip);
    public void PlayOpenDrawer() => PlaySFX(openDrawerClip);
    public void PlayCloseDrawer() => PlaySFX(closeDrawerClip);
    public void PlayOpenDoor() => PlaySFX(openDoorClip);

    private void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, volumeScale);
        }
    }
}