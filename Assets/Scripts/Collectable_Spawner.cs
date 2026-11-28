using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CollectableSpawner : MonoBehaviour
{
    [System.Serializable]
    public struct SpawnEntry
    {
        public string label;
        public GameObject prefab;
        [Tooltip("Higher weight = spawns more frequently")]
        [Min(1)] public int spawnWeight;
    }

    [Header("Prefabs & Weights")]
    [SerializeField] private List<SpawnEntry> itemsToSpawn = new List<SpawnEntry>();

    [Header("Spawn Area & Counts")]
    [SerializeField] private int totalItemsToSpawn = 15;
    [Tooltip("Radius around this spawner object to scatter items")]
    [SerializeField] private float spawnAreaRadius = 40f;
    [SerializeField] private float heightOffset = 0.5f;

    [Header("Collision Optimization")]
    [Tooltip("Minimum distance between spawned items so they do not stack")]
    [SerializeField] private float minDistanceBetweenItems = 2.5f;
    [Tooltip("Layers considered obstacles (e.g. Walls, Props) to avoid clipping")]
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float clearanceRadius = 0.45f;

    private readonly List<Vector3> spawnedPositions = new List<Vector3>();

    private void Start()
    {
        SpawnAllItems();
    }

    private void SpawnAllItems()
    {
        if (itemsToSpawn == null || itemsToSpawn.Count == 0) return;

        int totalWeight = 0;
        foreach (var entry in itemsToSpawn)
            totalWeight += entry.spawnWeight;

        int spawnedCount = 0;
        int maxAttempts = totalItemsToSpawn * 15; // Prevent infinite loops in tight maps

        for (int attempt = 0; attempt < maxAttempts && spawnedCount < totalItemsToSpawn; attempt++)
        {
            Vector3 randomPoint = transform.position + Random.insideUnitSphere * spawnAreaRadius;
            randomPoint.y = transform.position.y;

            // 1. Snap to valid walkable NavMesh floor (guarantees it is inside the level and not in walls)
            if (!NavMesh.SamplePosition(randomPoint, out NavMeshHit navHit, 4f, NavMesh.AllAreas))
                continue;

            Vector3 candidatePos = navHit.position + Vector3.up * heightOffset;

            // 2. Ensure no walls or props overlap the spawn spot
            if (Physics.CheckSphere(candidatePos, clearanceRadius, obstacleMask, QueryTriggerInteraction.Ignore))
                continue;

            // 3. Ensure items are spread out across the factory
            if (IsTooCloseToOtherItems(candidatePos))
                continue;

            GameObject prefab = PickWeightedPrefab(totalWeight);
            if (prefab != null)
            {
                Instantiate(prefab, candidatePos, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform);
                spawnedPositions.Add(candidatePos);
                spawnedCount++;
            }
        }

        Debug.Log($"[Spawner] Successfully spawned {spawnedCount}/{totalItemsToSpawn} collectables.");
    }

    private bool IsTooCloseToOtherItems(Vector3 pos)
    {
        float minSqrDist = minDistanceBetweenItems * minDistanceBetweenItems;
        for (int i = 0; i < spawnedPositions.Count; i++)
        {
            if ((spawnedPositions[i] - pos).sqrMagnitude < minSqrDist)
                return true;
        }
        return false;
    }

    private GameObject PickWeightedPrefab(int totalWeight)
    {
        int roll = Random.Range(0, totalWeight);
        int cumulative = 0;

        foreach (var entry in itemsToSpawn)
        {
            cumulative += entry.spawnWeight;
            if (roll < cumulative)
                return entry.prefab;
        }
        return itemsToSpawn[0].prefab;
    }

    // Visualize the spawn radius in the Scene editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.9f, 0.3f, 0.25f);
        Gizmos.DrawWireSphere(transform.position, spawnAreaRadius);
    }
}