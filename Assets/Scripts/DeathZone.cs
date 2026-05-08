using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager.instance.lives--;

        // 🔴 GAME OVER
        if (GameManager.instance.lives <= 0)
        {
            GameManager.instance.lives = 3;
            GameManager.instance.coins = 0;
            GameManager.instance.keys = 0;

            LevelManager.instance.RestartToFirstLevel();
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
            return;
        }

        // 🟡 NORMAL RESTART LEVEL
        LevelManager.instance.RestartLevel();
    }
}