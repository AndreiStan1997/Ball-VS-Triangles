using UnityEngine;

public class ShieldPickup : MonoBehaviour
{
    public float duration = 5f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager.instance.ActivateShield(duration);

        SoundManager.instance?.PlayShield();

        Destroy(gameObject); // acum e SAFE
    }
}