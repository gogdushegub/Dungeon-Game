using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 45f;
    [SerializeField] private int damage = 25;
    [SerializeField] private float lifeTime = 3f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        // Prevent bullet from passing through thin walls or fast enemies
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.useGravity = false;
    }

    private void Start()
    {
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Ignore the player who fired the shot
        if (other.CompareTag("Player")) return;

        // Check if the hit object (or its parent) has EnemyHealth / EnemyAI
        // Replace "EnemyHealth" and "TakeDamage" with your teammate's enemy health class name if different
        other.SendMessageUpwards("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);

        Destroy(gameObject);
    }
}