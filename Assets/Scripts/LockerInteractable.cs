using System.Collections.Generic;
using UnityEngine;

public class LockerInteractable : MonoBehaviour
{
    [System.Serializable]
    public struct LootOption
    {
        public string label;
        public GameObject prefab;
        [Min(1)] public int weight;
    }

    [Header("Door Rotation Settings")]
    [Tooltip("Drag the child door mesh (pivot must be on the hinge edge)")]
    [SerializeField] private Transform doorTransform;
    [SerializeField] private Vector3 openRotationOffset = new Vector3(0f, -105f, 0f);
    [SerializeField] private float openSpeed = 6f;
    [SerializeField] private AudioClip doorSound;

    [Header("Loot Spawn Settings")]
    [Tooltip("Empty child transform placed inside the locker shelf where loot will appear")]
    [SerializeField] private Transform lootSpawnPoint;
    [Tooltip("Probability (0 to 100%) that an item spawns inside this locker")]
    [Range(0f, 100f)]
    [SerializeField] private float spawnChance = 50f;
    [SerializeField] private List<LootOption> possibleLoot = new List<LootOption>();

    private Quaternion closedRotation;
    private Quaternion targetRotation;
    private bool isOpen = false;
    private bool playerInRange = false;

    private void Start()
    {
        if (doorTransform != null)
        {
            closedRotation = doorTransform.localRotation;
            targetRotation = closedRotation;
        }

        TrySpawnLootInside();
    }

    private void Update()
    {
        // Smoothly swing the locker door open or closed
        if (doorTransform != null)
        {
            doorTransform.localRotation = Quaternion.Slerp(
                doorTransform.localRotation,
                targetRotation,
                Time.deltaTime * openSpeed
            );
        }

        // Open/close when player is in front of the locker and presses E
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            ToggleDoor();
        }
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;
        targetRotation = isOpen
            ? closedRotation * Quaternion.Euler(openRotationOffset)
            : closedRotation;

        if (doorSound != null)
            AudioSource.PlayClipAtPoint(doorSound, transform.position);
    }

    private void TrySpawnLootInside()
    {
        if (lootSpawnPoint == null || possibleLoot == null || possibleLoot.Count == 0)
            return;

        // Roll percentage chance (e.g. 50% means half the lockers stay empty)
        if (Random.Range(0f, 100f) > spawnChance)
            return;

        int totalWeight = 0;
        foreach (var item in possibleLoot)
            totalWeight += item.weight;

        int roll = Random.Range(0, totalWeight);
        int cumulative = 0;

        foreach (var item in possibleLoot)
        {
            cumulative += item.weight;
            if (roll < cumulative)
            {
                if (item.prefab != null)
                {
                    Instantiate(item.prefab, lootSpawnPoint.position, lootSpawnPoint.rotation, lootSpawnPoint);
                }
                break;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;
    }

    // Draw a small yellow sphere in the Scene editor showing exact loot placement
    private void OnDrawGizmosSelected()
    {
        if (lootSpawnPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(lootSpawnPoint.position, 0.1f);
        }
    }
}