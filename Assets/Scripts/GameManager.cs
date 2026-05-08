using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject shieldVisual;

    [Header("UI")]
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI keysText;
    private Coroutine shieldRoutine;

    [Header("Stats")]
    public int coins = 0;
    public int lives = 3;
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public int keys = 0;

    public bool hasShield = false;

    public void ResetSpeed()
{
    moveSpeed = 5f;
}

    public void ResetJump()
{
    jumpForce = 10f;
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

    // reset coins la fiecare nivel
    coins = 0;

    // reset key
    keys = 0;

    // caută UI-ul din nou după reload
    coinText = GameObject.Find("CoinText")?.GetComponent<TMPro.TextMeshProUGUI>();
    livesText = GameObject.Find("LivesText")?.GetComponent<TMPro.TextMeshProUGUI>();
    keysText = GameObject.Find("KeysText")?.GetComponent<TMPro.TextMeshProUGUI>();

    FindShieldVisual();
    // actualizează UI cu valorile reale
    UpdateUI();
}

    void Awake()
    {
        // Singleton + persistență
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
        UpdateUI();
        FindShieldVisual();
        
        
    }

   

    // 💰 COINS
    public void AddCoin(int value)
    {
        coins += value;
        UpdateUI();
    }

    public bool SpendCoins(int cost)
    {
        if (coins >= cost)
        {
            coins -= cost;
            UpdateUI();
            return true;
        }

        return false;
    }

    // ❤️ VIEȚI
    public void AddLife(int amount)
    {
        lives += amount;
        UpdateUI();
    }

    public void LoseLife()
    {
        lives--;
        UpdateUI();

     if (lives <= 0)
        {
            lives=3;
            StartCoroutine(GoToMenu());
        }

        IEnumerator GoToMenu()
    {
        Debug.Log("GO TO MENU");

        yield return null; // lasă frame-ul să termine

        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }

    }


    // 🔑 CHEI
    public void AddKey(int amount)
    {
        keys += amount;
        UpdateUI();
    }

    // 🔄 UPDATE UI
    public void UpdateUI()
    {
        if (coinText != null)
            coinText.text = coins.ToString();

        if (livesText != null)
            livesText.text = lives.ToString();

        if (keysText != null)
        keysText.text = keys.ToString();
            
    }

    public void ActivateShield(float duration)
    {
        if (shieldRoutine != null)
            StopCoroutine(shieldRoutine);

        shieldRoutine = StartCoroutine(ShieldRoutine(duration));
    }

    IEnumerator ShieldRoutine(float duration)
    {
        hasShield = true;

        if (shieldVisual != null)
            shieldVisual.SetActive(true);

        float timer = duration;

        while (timer > 0f)
        {
            timer -= Time.unscaledDeltaTime;
            yield return null;
        }

        hasShield = false;

        if (shieldVisual != null)
            shieldVisual.SetActive(false);

        shieldRoutine = null;
    }

    void FindShieldVisual()
{
    GameObject player = GameObject.FindGameObjectWithTag("Player");

    if (player != null)
    {
        Transform shield = player.transform.Find("ShieldVisual");

        if (shield != null)
        {
            shieldVisual = shield.gameObject;
        }
        else
        {
            Debug.LogWarning("❌ ShieldVisual nu există pe Player!");
        }
    }
    else
    {
        Debug.LogWarning("❌ Player nu a fost găsit!");
    }
}

    public void CheckLives()
{
    if (lives <= 0)
    {
        lives = 3;
        coins = 0;
        keys = 0;
        LevelManager.instance.RestartToFirstLevel();
        SceneManager.LoadScene("MainMenu");
    }
}

}