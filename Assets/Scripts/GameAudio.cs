using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class GameAudio : MonoBehaviour
{
    [Header("Sound Settings")]
    [Range(0f, 1f)]
    public float volume = 0.5f;

    private AudioSource audioSource;

    private AudioClip coinSound;
    private AudioClip winSound;
    private AudioClip loseSound;

    private const int sampleRate = 44100;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;

        // Coin collection sound
        coinSound = CreateSound(
            "Coin",
            new float[] { 880f, 1320f },
            0.09f
        );

        // Winning sound
        winSound = CreateSound(
            "Victory",
            new float[]
            {
                523.25f,
                659.25f,
                783.99f,
                1046.50f,
                1318.51f
            },
            0.18f
        );

        // Game over sound
        loseSound = CreateSound(
            "GameOver",
            new float[]
            {
                392f,
                329.63f,
                261.63f,
                196f
            },
            0.25f
        );
    }

    AudioClip CreateSound(
        string soundName,
        float[] frequencies,
        float duration)
    {
        int samplesPerNote =
            Mathf.RoundToInt(sampleRate * duration);

        int totalSamples =
            samplesPerNote * frequencies.Length;

        float[] samples = new float[totalSamples];

        for (int note = 0; note < frequencies.Length; note++)
        {
            for (int i = 0; i < samplesPerNote; i++)
            {
                float time = (float)i / sampleRate;

                float progress =
                    (float)i / (samplesPerNote - 1);

                float envelope =
                    Mathf.Sin(Mathf.PI * progress);

                float wave = Mathf.Sin(
                    2f * Mathf.PI *
                    frequencies[note] * time
                );

                samples[note * samplesPerNote + i] =
                    wave * envelope * 0.6f;
            }
        }

        AudioClip clip = AudioClip.Create(
            soundName,
            totalSamples,
            1,
            sampleRate,
            false
        );

        clip.SetData(samples, 0);

        return clip;
    }

    public void PlayCoin()
    {
        audioSource.PlayOneShot(coinSound, volume);
    }

    public void PlayWin()
    {
        audioSource.PlayOneShot(winSound, volume);
    }

    public void PlayLose()
    {
        audioSource.PlayOneShot(loseSound, volume);
    }

    public void StopSounds()
    {
        audioSource.Stop();
    }

    void OnDestroy()
    {
        if (coinSound != null)
            Destroy(coinSound);

        if (winSound != null)
            Destroy(winSound);

        if (loseSound != null)
            Destroy(loseSound);
    }
}
