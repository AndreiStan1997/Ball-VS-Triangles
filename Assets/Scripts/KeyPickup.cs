using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.keys += 1;

            SoundManager.instance?.PlayKey(); // sau PlayKey dacă ai

            Destroy(gameObject);
        }
    }
}