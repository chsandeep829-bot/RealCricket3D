using UnityEngine;

/// <summary>
/// Self-contained placeholder match audio for the offline prototype.
/// Synthesizes short UI/gameplay cues at runtime so the project has no unlicensed
/// audio dependencies. Replace these tones with properly licensed cricket recordings
/// before release.
/// </summary>
[DisallowMultipleComponent]
public sealed class CricketMatchAudioDirector : MonoBehaviour
{
    [SerializeField, Range(0f, 0.25f)] private float crowdVolume = 0.035f;
    [SerializeField, Range(0f, 1f)] private float effectsVolume = 0.45f;
    [SerializeField, Min(0.05f)] private float statePollInterval = 0.12f;

    private const int SampleRate = 22050;
    private MatchManager match;
    private AudioSource ambienceSource;
    private AudioSource effectsSource;
    private AudioClip ambienceClip;
    private AudioClip runClip;
    private AudioClip boundaryClip;
    private AudioClip wicketClip;
    private AudioClip overClip;
    private AudioClip resultClip;
    private int lastRuns;
    private int lastWickets;
    private int lastLegalBalls;
    private bool lastMatchCompleted;
    private float nextPoll;

    private void Awake()
    {
        match = GetComponent<MatchManager>();
        if (match == null) match = FindFirstObjectByType<MatchManager>();

        ambienceSource = gameObject.AddComponent<AudioSource>();
        ambienceSource.loop = true;
        ambienceSource.playOnAwake = false;
        ambienceSource.spatialBlend = 0f;
        ambienceSource.volume = crowdVolume;

        effectsSource = gameObject.AddComponent<AudioSource>();
        effectsSource.playOnAwake = false;
        effectsSource.spatialBlend = 0f;
        effectsSource.volume = effectsVolume;

        ambienceClip = CreateCrowdBed();
        runClip = CreateTone("RunCue", new[] { 520f, 680f }, 0.11f, 0.12f);
        boundaryClip = CreateTone("BoundaryCue", new[] { 660f, 830f, 990f }, 0.28f, 0.18f);
        wicketClip = CreateTone("WicketCue", new[] { 390f, 310f, 240f }, 0.42f, 0.20f);
        overClip = CreateTone("OverCue", new[] { 740f, 880f }, 0.32f, 0.15f);
        resultClip = CreateTone("ResultCue", new[] { 523f, 659f, 784f, 1046f }, 0.65f, 0.17f);
    }

    private void Start()
    {
        if (match != null)
        {
            lastRuns = match.Runs;
            lastWickets = match.Wickets;
            lastLegalBalls = match.LegalBalls;
            lastMatchCompleted = match.IsMatchCompleted;
        }

        if (ambienceSource != null && ambienceClip != null)
        {
            ambienceSource.clip = ambienceClip;
            ambienceSource.volume = crowdVolume;
            ambienceSource.Play();
        }
    }

    private void Update()
    {
        if (match == null || Time.unscaledTime < nextPoll) return;
        nextPoll = Time.unscaledTime + statePollInterval;

        if (match.Wickets > lastWickets)
            Play(wicketClip);
        else if (match.Runs - lastRuns >= 6)
            Play(boundaryClip);
        else if (match.Runs > lastRuns)
            Play(runClip);

        if (match.LegalBalls / 6 > lastLegalBalls / 6)
            Play(overClip);

        if (!lastMatchCompleted && match.IsMatchCompleted)
            Play(resultClip);

        lastRuns = match.Runs;
        lastWickets = match.Wickets;
        lastLegalBalls = match.LegalBalls;
        lastMatchCompleted = match.IsMatchCompleted;
    }

    public void SetCrowdVolume(float volume)
    {
        crowdVolume = Mathf.Clamp(volume, 0f, 0.25f);
        if (ambienceSource != null) ambienceSource.volume = crowdVolume;
    }

    public void SetEffectsVolume(float volume)
    {
        effectsVolume = Mathf.Clamp01(volume);
        if (effectsSource != null) effectsSource.volume = effectsVolume;
    }

    private void Play(AudioClip clip)
    {
        if (clip != null && effectsSource != null)
            effectsSource.PlayOneShot(clip, effectsVolume);
    }

    private static AudioClip CreateTone(string clipName, float[] frequencies, float duration, float volume)
    {
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] samples = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)SampleRate;
            float fadeIn = Mathf.Clamp01(t / 0.012f);
            float fadeOut = Mathf.Clamp01((duration - t) / 0.075f);
            float envelope = fadeIn * fadeOut;
            float sample = 0f;
            for (int f = 0; f < frequencies.Length; f++)
                sample += Mathf.Sin(2f * Mathf.PI * frequencies[f] * t) / frequencies.Length;
            samples[i] = sample * envelope * volume;
        }

        AudioClip clip = AudioClip.Create(clipName, count, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static AudioClip CreateCrowdBed()
    {
        const float duration = 3f;
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] samples = new float[count];
        uint noiseState = 0x6D2B79F5u;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)SampleRate;
            noiseState = noiseState * 1664525u + 1013904223u;
            float noise = ((noiseState >> 8) / 16777216f) * 2f - 1f;
            float swell = 0.55f + 0.45f * Mathf.Sin(2f * Mathf.PI * 0.22f * t);
            float bed = Mathf.Sin(2f * Mathf.PI * 118f * t) * 0.25f
                      + Mathf.Sin(2f * Mathf.PI * 173f * t) * 0.15f
                      + noise * 0.035f;
            samples[i] = bed * swell * 0.22f;
        }

        AudioClip clip = AudioClip.Create("ProceduralCrowdAmbiencePlaceholder", count, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private void OnDestroy()
    {
        DestroyRuntimeClip(ambienceClip);
        DestroyRuntimeClip(runClip);
        DestroyRuntimeClip(boundaryClip);
        DestroyRuntimeClip(wicketClip);
        DestroyRuntimeClip(overClip);
        DestroyRuntimeClip(resultClip);
    }

    private static void DestroyRuntimeClip(AudioClip clip)
    {
        if (clip != null) Destroy(clip);
    }
}
