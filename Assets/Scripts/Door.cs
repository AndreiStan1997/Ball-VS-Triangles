using UnityEngine;

public class Door : MonoBehaviour
{
    public bool destroyDoor = true;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // 🔑 verifică dacă ai cheie
        if (GameManager.instance.keys > 0)
        {
            // consumă cheia
            GameManager.instance.keys -= 1;

            // 🔊 sunet ușă
            SoundManager.instance?.PlayDoor();

            // 🚪 deschide / elimină ușa
            if (destroyDoor)
            {
                Destroy(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
        else
        {
            Debug.Log("❌ You need a key!");
        }
    }
}