using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TMP_Text coinsText;
    public TMP_Text livesText;
    public TMP_Text keyText;

    void Update()
    {
        if (GameManager.instance == null) return;

        coinsText.text = GameManager.instance.coins.ToString();
        livesText.text = GameManager.instance.lives.ToString();
        keyText.text = GameManager.instance.keys.ToString();
    }
}