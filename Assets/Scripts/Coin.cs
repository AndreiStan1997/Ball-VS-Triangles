using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Adaugă scor
            GameManager.instance.AddCoin(value);

            // 🔊 Sunet
            if (SoundManager.instance != null)
                SoundManager.instance.PlayCoin();

            // Distruge coin
            Destroy(gameObject);
        }
    }
}