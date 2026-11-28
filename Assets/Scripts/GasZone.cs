using UnityEngine;

// Toxic gas area: damages the player a little at a time while they stay inside.
[RequireComponent(typeof(Collider))]
public class GasZone : MonoBehaviour
{
    [SerializeField] private int damagePerTick = 5;
    [SerializeField] private float tickInterval = 1f; // seconds between each damage

    private PlayerHealth player;
    private float nextTick;

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerHealth health))
        {
            player = health;
            nextTick = Time.time + tickInterval; // first damage after one tick, not instantly
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out PlayerHealth _)) player = null;
    }

    void Update()
    {
        if (player == null || Time.time < nextTick) return;

        nextTick = Time.time + tickInterval;
        player.TakeDamage(damagePerTick);
    }
}