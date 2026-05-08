using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private Vector3 posA;
    private Vector3 posB;
    private Vector3 target;

    void Start()
    {
        // salvăm pozițiile fixe
        posA = pointA.position;
        posB = pointB.position;

        target = posB;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, target) < 0.05f)
        {
            target = (target == posA) ? posB : posA;
        }
    }
}