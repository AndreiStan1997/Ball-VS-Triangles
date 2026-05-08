using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneStartCheck : MonoBehaviour
{
    void Start()
    {
        if (GameManager.instance != null && GameManager.instance.lives <= 0)
        {
            GameManager.instance.lives = 3;
            SceneManager.LoadScene("MainMenu");
        }
    }
}