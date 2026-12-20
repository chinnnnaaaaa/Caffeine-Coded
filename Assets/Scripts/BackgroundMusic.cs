using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BackgroundMusic : MonoBehaviour
{
    [Header("Music Settings")]

    [Range(0f, 1f)]
    public float musicVolume = 0.18f;

    private AudioSource musicSource;
    private AudioClip backgroundMusic;

    private const int sampleRate = 44100;

    public bool IsMuted { get; private set; }

    void Awake()
    {
        musicSource = GetComponent<AudioSource>();

        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;
        musicSource.volume = musicVolume;

        backgroundMusic = GenerateMusic();

        musicSource.clip = backgroundMusic;
    }

    void Start()
    {
        musicSource.Play();
    }

    AudioClip GenerateMusic()
    {
        // Original cheerful adventure melody
        float[] melody =
        {
            523.25f, 659.25f, 783.99f, 659.25f,
            587.33f, 659.25f, 523.25f, 0f,

            659.25f, 783.99f, 880.00f, 783.99f,
            659.25f, 587.33f, 523.25f, 0f,

            440.00f, 523.25f, 659.25f, 523.25f,
            440.00f, 493.88f, 523.25f, 0f,

            392.00f, 493.88f, 587.33f, 659.25f,
            587.33f, 493.88f, 392.00f, 0f,

            523.25f, 587.33f, 659.25f, 783.99f,
            880.00f, 783.99f, 659.25f, 0f,

            698.46f, 659.25f, 587.33f, 523.25f,
            587.33f, 659.25f, 698.46f, 0f,

            783.99f, 880.00f, 1046.50f, 880.00f,
            783.99f, 659.25f, 587.33f, 0f,

            659.25f, 587.33f, 523.25f, 392.00f,
            440.00f, 493.88f, 523.25f, 0f
        };

        // Lower accompaniment notes
        float[] bassNotes =
        {
            130.81f,
            130.81f,
            110.00f,
            98.00f,
            130.81f,
            87.31f,
            98.00f,
            130.81f
        };

        float noteDuration = 0.22f;

        int samplesPerNote =
            Mathf.RoundToInt(sampleRate * noteDuration);

        int totalSamples =
            melody.Length * samplesPerNote;

        float[] samples = new float[totalSamples];

        for (int note = 0; note < melody.Length; note++)
        {
            float frequency = melody[note];
            float bassFrequency = bassNotes[note / 8];

            for (int i = 0; i < samplesPerNote; i++)
            {
                float time = (float)i / sampleRate;

                float progress =
                    (float)i / (samplesPerNote - 1);

                float envelope =
                    Mathf.Sin(Mathf.PI * progress);

                float melodyWave = 0f;

                if (frequency > 0f)
                {
                    melodyWave =
                        Mathf.Sin(
                            2f * Mathf.PI * frequency * time
                        ) * 0.45f;

                    melodyWave +=
                        Mathf.Sin(
                            4f * Mathf.PI * frequency * time
                        ) * 0.10f;
                }

                float bassWave = 0f;

                if (note % 2 == 0)
                {
                    bassWave =
                        Mathf.Sin(
                            2f * Mathf.PI *
                            bassFrequency * time
                        ) * 0.25f;
                }

                samples[note * samplesPerNote + i] =
                    (melodyWave + bassWave) * envelope;
            }
        }

        AudioClip clip = AudioClip.Create(
            "DucksGoldenAdventureMusic",
            totalSamples,
            1,
            sampleRate,
            false
        );

        clip.SetData(samples, 0);

        return clip;
    }

    public void ToggleMusic()
    {
        IsMuted = !IsMuted;
        musicSource.mute = IsMuted;
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        musicSource.volume = musicVolume;
    }

    void OnDestroy()
    {
        if (backgroundMusic != null)
        {
            Destroy(backgroundMusic);
        }
    }
}