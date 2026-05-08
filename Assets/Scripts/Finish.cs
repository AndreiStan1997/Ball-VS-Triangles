using UnityEngine;

public class Finish : MonoBehaviour
{
    private bool finished = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (finished) return;
        if (!other.CompareTag("Player")) return;

        finished = true;

        // optional sound
        // SoundManager.instance?.PlayWin();

        if (LevelManager.instance != null)
        {
            GameManager.instance.coins = 0;
            GameManager.instance.keys = 0;
            LevelManager.instance.LoadNextLevel();
        }
    }
}