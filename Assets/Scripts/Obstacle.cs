using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float speed = 5f;
    private float deadZone = -6f;

    void Update()
    {
        transform.position += Vector3.down * speed * Time.deltaTime;

        if (transform.position.y < deadZone)
        {
            Destroy(gameObject);
        }
    }
}
