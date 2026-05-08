using UnityEngine;

public class CubeRotate : MonoBehaviour
{
    public float speed = 100f;

    void Update()
    {
        transform.Rotate(1f * speed * Time.deltaTime,
                         1f * speed * Time.deltaTime,
                         0f);
    }
}