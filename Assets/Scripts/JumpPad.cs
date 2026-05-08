using UnityEngine;

public class JumpPad : MonoBehaviour
{
    public float jumpForce = 12f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            // 🔥 resetăm viteza pe verticală pentru consistență
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

            // 🚀 aplicăm forța de săritură
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        // 🔊 sunet
        SoundManager.instance?.PlayJumpPad();
    }
}