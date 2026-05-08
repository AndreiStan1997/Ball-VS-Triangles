using UnityEngine;

public class ShopUI : MonoBehaviour
{
    public static ShopUI Instance;

    [SerializeField] private GameObject shopUI;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        shopUI.SetActive(false);
    }

    public void OpenShop()
    {
        shopUI.SetActive(true);
        Time.timeScale = 0f;
    }

    public void CloseShop()
    {
        shopUI.SetActive(false);
        Time.timeScale = 1f;
    }
}