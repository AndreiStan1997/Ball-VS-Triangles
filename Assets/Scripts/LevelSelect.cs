using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelSelect : MonoBehaviour
{
    public GameObject buttonPrefab;
    public Transform content;
    public int totalLevels = 100;

    void Start()
    {
        GenerateButtons();
    }

    void GenerateButtons()
    {
        for (int i = 0; i < totalLevels; i++)
        {
            GameObject btn = Instantiate(buttonPrefab, content);

            int levelIndex = i;

            btn.GetComponentInChildren<TMP_Text>().text = (i + 1).ToString();

            btn.GetComponent<Button>().onClick.AddListener(() =>
            {
                PlayerPrefs.SetInt("SelectedLevel", levelIndex);
                SceneManager.LoadScene("GameScene");
            });
        }
    }
}