using UnityEngine;

public class LevelMusic : MonoBehaviour
{
    public AudioClip music;

    void Start()
    {
        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlayMusic(music);
        }
    }
}