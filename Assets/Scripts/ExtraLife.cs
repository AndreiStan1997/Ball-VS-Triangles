using UnityEngine;

public class ExtraLife : MonoBehaviour
{
    public int lifeAmount = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Adaugă viață
            GameManager.instance.AddLife(lifeAmount);

            // 🔊 Sunet
            if (SoundManager.instance != null)
                SoundManager.instance.PlayExtraLife();

            // Distruge obiectul
            Destroy(gameObject);
        }
    }
}