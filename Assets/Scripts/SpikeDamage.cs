using UnityEngine;

// Hurts the player when the spikes touch them (once per cooldown).
public class SpikeDamage : MonoBehaviour
{
    [SerializeField] private int damage = 20;
    [SerializeField] private float cooldown = 1f; // stops it hitting every frame

    private float nextHit;

    void OnTriggerEnter(Collider other)
    {
        if (Time.time < nextHit || !other.TryGetComponent(out PlayerHealth health)) return;

        nextHit = Time.time + cooldown;
        health.TakeDamage(damage);
    }
}