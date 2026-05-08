using UnityEngine;
using UnityEngine.SceneManagement;
public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [Header("Audio Sources")]
    public AudioSource sfxSource;
    public AudioSource musicSource;

    [Header("Sound Effects")]
    public AudioClip jumpSound;
    public AudioClip coinSound;
    public AudioClip keySound;
    public AudioClip shieldPickupSound;
    public AudioClip doorOpenSound;
    public AudioClip extraLifeSound;
    public AudioClip jumpPadSound;

    [Header("Music")]
    public AudioClip backgroundMusic;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        PlayMusic(backgroundMusic);
    }

    // 🔊 SFX simplu (fără efecte)
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;

        sfxSource.PlayOneShot(clip);
    }

    // 🔹 Funcții clare
    public void PlayJump() => PlaySFX(jumpSound);
    public void PlayCoin() => PlaySFX(coinSound);
    public void PlayKey() => PlaySFX(keySound);
    public void PlayShield() => PlaySFX(shieldPickupSound);
    public void PlayDoor() => PlaySFX(doorOpenSound);
    public void PlayExtraLife() => PlaySFX(extraLifeSound);
    public void PlayJumpPad() => PlaySFX(jumpPadSound);

    // 🎵 Muzică
   public void PlayMusic(AudioClip clip)
{
    if (clip == null) return;

    musicSource.Stop();

    musicSource.clip = clip;
    musicSource.loop = true;
    musicSource.Play();

    Debug.Log("Playing music: " + clip.name);
}

    public void StopMusic()
{
    musicSource.Stop();
    musicSource.clip = null;
}

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Scene loaded: " + scene.name);

        if (scene.name == "MainMenu")
        {
            StopMusic();
        }
        else
        {
            PlayMusic(backgroundMusic);
        }
    }

}