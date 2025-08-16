using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public Vector3 direction;

    void Update()
    {
        // Move the bullet in the specified direction
        transform.Translate(direction * speed * Time.deltaTime, Space.World);

        // Destroy the bullet after it moves far from the scene
        if (transform.position.magnitude > 100f)
        {
            Destroy(gameObject);
        }
    }
}
