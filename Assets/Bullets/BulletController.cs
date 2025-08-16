using UnityEngine;

public class BulletController : MonoBehaviour
{
    public float speed = 10f;
    private Vector3 direction;
    public AudioClip shootSound;  // Reference to the shooting sound clip
    private AudioSource audioSource;  // AudioSource component

    void Start()
    {
        audioSource = GetComponent<AudioSource>();  // Get the AudioSource component
        audioSource.PlayOneShot(shootSound);
        Destroy(gameObject, 5f);  // Destroy the bullet after lifetime
    }

    // Set direction and speed from the shooting script
    public void SetDirection(Vector3 shootDirection, float bulletSpeed)
    {
        direction = shootDirection.normalized;
        speed = bulletSpeed;
    }

    void Update()
    {
        // Move the bullet in the given direction
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Bullet hit the player!");
            Destroy(gameObject);
        }
    }
}
