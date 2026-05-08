using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    public GameObject[] levels;
    public Transform levelContainer;

    private GameObject currentLevel;
    private int currentIndex = 0;

    private PlayerMovement player;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        player = PlayerMovement.Instance;

        if (PlayerPrefs.HasKey("SelectedLevel"))
        currentIndex = PlayerPrefs.GetInt("SelectedLevel");

        LoadLevel(currentIndex);
    }

    public void LoadNextLevel()
    {
        currentIndex++;
        LoadLevel(currentIndex);
    }

    public void RestartLevel()
    {
        GameManager.instance.coins = 0;
        GameManager.instance.keys = 0;
        
        LoadLevel(currentIndex);
    }

    void LoadLevel(int index)
    {
        if (currentLevel != null)
            Destroy(currentLevel);

        if (index >= levels.Length)
        {
            Debug.Log("GAME COMPLETED");
            return;
        }

        currentLevel = Instantiate(levels[index], Vector3.zero, Quaternion.identity, levelContainer);

        Transform spawn = currentLevel.transform.Find("PlayerStart");

        if (spawn == null)
        {
            Debug.LogError("PlayerStart not found in level!");
            return;
        }

        player.transform.position = spawn.position;
    }

    public void RestartToFirstLevel()
    {
        currentIndex = 0;
        LoadLevel(currentIndex);
    }
}