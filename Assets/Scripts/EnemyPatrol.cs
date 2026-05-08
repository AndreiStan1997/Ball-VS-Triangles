using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public Transform pointA;
    public Transform pointB;

    private Vector3 posA;
    private Vector3 posB;
    private Vector3 target;
    

    void Start()
    {
        // 🔥 salvăm pozițiile FIXE în lume
        posA = pointA.position;
        posB = pointB.position;

        target = posB;
    }

    void Update()
    {
        // 👣 mișcare stânga-dreapta
        transform.position = Vector2.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );

        // 🔁 schimbă direcția
        if (Vector2.Distance(transform.position, target) < 0.1f)
        {
            target = (target == posA) ? posB : posA;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // 🛡️ dacă ai shield → nu se întâmplă nimic
        if (GameManager.instance != null && GameManager.instance.hasShield)
        {
            Debug.Log("Shield protected player!");
            return;
        }

        // 💥 fără shield → restart level
            GameManager.instance.lives -= 1;

            GameManager.instance.CheckLives();

        if (LevelManager.instance != null)
        {
            LevelManager.instance.RestartLevel();
        }
    }
}