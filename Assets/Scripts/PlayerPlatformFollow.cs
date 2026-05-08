using UnityEngine;

public class PlayerPlatformFollow : MonoBehaviour
{
    private Rigidbody2D rb;
    private Transform currentPlatform;
    private Vector3 lastPlatformPos;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Platform"))
        {
            currentPlatform = other.transform;
            lastPlatformPos = currentPlatform.position;
        }
    }

    void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Platform"))
        {
            currentPlatform = null;
        }
    }

    void FixedUpdate()
    {
        if (currentPlatform == null) return;

        Vector3 delta = currentPlatform.position - lastPlatformPos;

        rb.position += (Vector2)delta;

        lastPlatformPos = currentPlatform.position;
    }
}