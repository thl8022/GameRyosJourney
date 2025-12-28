using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Source para Efeitos")]
    public AudioSource sfxSource;

    [Header("Audio Source para Música")]
    public AudioSource musicSource;

    [Header("Clipes de Som")]
    public AudioClip swordSlash;
    public AudioClip hitEnemy;
    public AudioClip playerHurt;
    public AudioClip fallDeath;
    public AudioClip powerUp;
    public AudioClip jumpSound;

    [Header("Música de Fundo")]
    public AudioClip backgroundMusic;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // 🔊 Tocar música automaticamente
            if (backgroundMusic != null)
                PlayMusic(backgroundMusic);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip);
    }

    public void PlayMusic(AudioClip music)
    {
        if (musicSource == null || music == null)
            return;

        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.Play();
    }
}
