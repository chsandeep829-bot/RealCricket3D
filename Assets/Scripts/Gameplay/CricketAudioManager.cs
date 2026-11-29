using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Central audio manager for REAL CRICKET 3D. Provides separate Music, SFX and Crowd
/// buses, mute toggles and simple helpers to avoid overlapping continuous ambience.
/// Assign an AudioMixer with exposed parameters "MusicVol", "SfxVol", "CrowdVol".
/// </summary>
public class CricketAudioManager : MonoBehaviour
{
    public static CricketAudioManager Instance { get; private set; }

    [Header("Mixer")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private string musicParam = "MusicVol";
    [SerializeField] private string sfxParam = "SfxVol";
    [SerializeField] private string crowdParam = "CrowdVol";

    [Header("Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource crowdSource;

    [Header("Clips")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip matchMusic;
    [SerializeField] private AudioClip crowdAmbience;
    [SerializeField] private AudioClip crowdApplause;
    [SerializeField] private AudioClip boundaryCheer;
    [SerializeField] private AudioClip sixCheer;
    [SerializeField] private AudioClip wicketCheer;
    [SerializeField] private AudioClip batImpact;
    [SerializeField] private AudioClip ballBounce;
    [SerializeField] private AudioClip ballRolling;
    [SerializeField] private AudioClip stumpsHit;
    [SerializeField] private AudioClip footsteps;
    [SerializeField] private AudioClip whistle;
    [SerializeField] private AudioClip uiClick;

    [Header("Volumes (0..1)")]
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float crowdVolume = 0.8f;

    [Header("Mute")]
    [SerializeField] private bool musicMuted;
    [SerializeField] private bool sfxMuted;
    [SerializeField] private bool crowdMuted;

    private bool ambiencePlaying;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        ApplyVolumes();
    }

    public void ApplyVolumes()
    {
        SetMixer(musicParam, musicMuted ? 0f : musicVolume);
        SetMixer(sfxParam, sfxMuted ? 0f : sfxVolume);
        SetMixer(crowdParam, crowdMuted ? 0f : crowdVolume);
    }

    private void SetMixer(string param, float linear)
    {
        if (mixer == null || string.IsNullOrEmpty(param)) return;
        // Convert linear 0..1 to dB.
        float db = (linear <= 0.0001f) ? -80f : 20f * Mathf.Log10(linear);
        mixer.SetFloat(param, db);
    }

    public void SetMusicVolume(float v) { musicVolume = Mathf.Clamp01(v); ApplyVolumes(); }
    public void SetSfxVolume(float v) { sfxVolume = Mathf.Clamp01(v); ApplyVolumes(); }
    public void SetCrowdVolume(float v) { crowdVolume = Mathf.Clamp01(v); ApplyVolumes(); }
    public void SetMusicMuted(bool m) { musicMuted = m; ApplyVolumes(); }
    public void SetSfxMuted(bool m) { sfxMuted = m; ApplyVolumes(); }
    public void SetCrowdMuted(bool m) { crowdMuted = m; ApplyVolumes(); }

    public void PlayMusic(bool match)
    {
        if (musicSource == null) return;
        var clip = match ? matchMusic : menuMusic;
        if (clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic() { if (musicSource != null) musicSource.Stop(); }

    public void PlayCrowdAmbience()
    {
        if (crowdSource == null || crowdAmbience == null) return;
        if (ambiencePlaying) return;
        crowdSource.clip = crowdAmbience;
        crowdSource.loop = true;
        crowdSource.Play();
        ambiencePlaying = true;
    }

    public void StopCrowdAmbience()
    {
        if (crowdSource != null) crowdSource.Stop();
        ambiencePlaying = false;
    }

    public void PlaySfx(AudioClip clip, float volumeScale = 1f)
    {
        if (sfxSource == null || clip == null || sfxMuted) return;
        sfxSource.PlayOneShot(clip, volumeScale);
    }

    // Convenience gameplay triggers
    public void OnBatImpact() { PlaySfx(batImpact); }
    public void OnBallBounce() { PlaySfx(ballBounce); }
    public void OnStumpsHit() { PlaySfx(stumpsHit); }
    public void OnWhistle() { PlaySfx(whistle); }
    public void OnUiClick() { PlaySfx(uiClick); }
    public void OnBoundary() { PlaySfx(boundaryCheer); }
    public void OnSix() { PlaySfx(sixCheer); }
    public void OnWicket() { PlaySfx(wicketCheer); }
    public void OnApplause() { PlaySfx(crowdApplause); }

    public void PlayFootstep() { PlaySfx(footsteps, 0.6f); }
    public void PlayBallRolling(bool play)
    {
        if (sfxSource == null || ballRolling == null) return;
        // Reuse a dedicated one-shot loop via PlayOneShot is not ideal; keep simple.
        if (play) PlaySfx(ballRolling, 0.5f);
    }
}
