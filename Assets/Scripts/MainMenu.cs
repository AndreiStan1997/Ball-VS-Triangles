using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        PlayerPrefs.SetInt("SelectedLevel", 0); // primul level
        SceneManager.LoadScene("GameScene");
    }

    public void OpenLevelSelect()
    {
        SceneManager.LoadScene("LevelSelect");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Am iesit din joc.");
        
    }

    void Start()
    {
        if (SoundManager.instance != null)
        {
            SoundManager.instance.StopMusic();
        }
    }
}