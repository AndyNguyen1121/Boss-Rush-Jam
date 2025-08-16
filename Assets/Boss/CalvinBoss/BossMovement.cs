using UnityEngine;
using System.Collections;

public class BossMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public Transform[] waypoints;  // Array of waypoints
    public float moveSpeed = 5f;   // Movement speed
    private int currentWaypointIndex = 0;   // Index of the current waypoint
    private BossHealth health;
    private Animator animator;

    // Flag to determine if cinematic is playing
    public bool isMovementStoppedCinematic { get; set; }
    private bool isMovementStoppedStunned = false;
    public bool isMovementStopped { get { return isMovementStoppedCinematic || isMovementStoppedStunned; } set { } }

    void Start()
    {
        animator = GetComponent<Animator>();
        health = GetComponent<BossHealth>();
    }

    void Update()
    {
        if (health.isDead) return;
        isMovementStoppedStunned = animator.GetBool("IsStunned");

        // Only handle movement if not in cinematic
        if (!isMovementStopped)
            HandleMovement();
    }

    // Move the boss between waypoints
    void HandleMovement()
    {
        if (waypoints.Length == 0) return;

        Transform targetWaypoint = waypoints[currentWaypointIndex];
        Vector3 direction = (targetWaypoint.position - transform.position).normalized;
        direction.y = 0f;
        transform.position += direction * moveSpeed * Time.deltaTime;

        // Check if close to the current waypoint
        if (Vector3.Distance(transform.position, targetWaypoint.position) < 3f)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
    }
}
