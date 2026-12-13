using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private const string MutedKey = "sound_muted";

    public static SoundManager Instance { get; private set; }

    public bool IsMuted { get; private set; }

    [SerializeField] private AudioSource sfxSource;

    [Header("Music")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] [Range(0f, 1f)] private float musicVolume = 0.5f;

    [Header("UI")]
    [SerializeField] private AudioClip uiClick;
    [SerializeField] private AudioClip popupOpen;
    [SerializeField] private AudioClip popupClose;
    [SerializeField] private AudioClip rankingOpen;

    [Header("Gameplay")]
    [SerializeField] private AudioClip objectDrop;
    [SerializeField] private AudioClip objectCollision;
    [SerializeField] private AudioClip gameOver;
    [SerializeField] private AudioClip topMergeFanfare;

    // Index i = the sound for merging a pair of level-i items (Merge_Level_1.wav is index 0).
    [SerializeField] private AudioClip[] mergeLevelClips;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        IsMuted = PlayerPrefs.GetInt(MutedKey, 0) == 1;
        Apply();
        PlayMusic();
    }

    private void PlayMusic()
    {
        if (musicSource == null || bgmClip == null) return;

        musicSource.clip = bgmClip;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.playOnAwake = false;
        musicSource.Play();
    }

    public void ToggleMute()
    {
        SetMuted(!IsMuted);
    }

    public void SetMuted(bool muted)
    {
        IsMuted = muted;
        PlayerPrefs.SetInt(MutedKey, muted ? 1 : 0);
        PlayerPrefs.Save();
        Apply();
    }

    private void Apply()
    {
        AudioListener.volume = IsMuted ? 0f : 1f;
    }

    public void PlayUIClick() => Play(uiClick);
    public void PlayPopupOpen() => Play(popupOpen);
    public void PlayPopupClose() => Play(popupClose);
    public void PlayRankingOpen() => Play(rankingOpen);
    public void PlayObjectDrop() => Play(objectDrop);
    public void PlayObjectCollision() => Play(objectCollision);
    public void PlayGameOver() => Play(gameOver);
    public void PlayTopMergeFanfare() => Play(topMergeFanfare);

    public void PlayMergeSound(int level)
    {
        if (mergeLevelClips == null || level < 0 || level >= mergeLevelClips.Length) return;
        Play(mergeLevelClips[level]);
    }

    private void Play(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip);
    }
}
