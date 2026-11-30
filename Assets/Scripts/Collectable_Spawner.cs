using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CollectableSpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnEntry
    {
        public GameObject prefab;
        public int weight = 1;
    }

    [Header("Spawn Settings")]
    [SerializeField] private List<SpawnEntry> itemsToSpawn = new List<SpawnEntry>();
    [SerializeField] private int targetCount = 15;
    [SerializeField] private float minDistanceBetweenItems = 3.0f;
    [SerializeField] private float wallClearanceRadius = 0.6f;
    [SerializeField] private float spawnHeightOffset = 0.25f;

    [Header("Exclusion Zones (e.g., Boss Room)")]
    [SerializeField] private List<Collider> excludedZones = new List<Collider>();

    [Header("Level Bounds (Auto-detected from NavMesh if empty)")]
    [SerializeField] private BoxCollider customSpawnArea;

    private readonly List<Vector3> spawnedPositions = new List<Vector3>();

    private void Start()
    {
        SpawnEvenly();
    }

    public void SpawnEvenly()
    {
        if (itemsToSpawn == null || itemsToSpawn.Count == 0 || targetCount <= 0)
            return;

        spawnedPositions.Clear();

        // 1. Determine level bounds from customSpawnArea or baked NavMesh triangulation
        Bounds mapBounds = GetSpawnBounds();

        // 2. Build a 2D grid proportional to the map's aspect ratio so items spread evenly
        float aspect = Mathf.Max(0.25f, mapBounds.size.x / Mathf.Max(0.1f, mapBounds.size.z));
        int cols = Mathf.Max(1, Mathf.RoundToInt(Mathf.Sqrt(targetCount * aspect)));
        int rows = Mathf.Max(1, Mathf.CeilToInt((float)targetCount / cols));

        float cellWidth = mapBounds.size.x / cols;
        float cellDepth = mapBounds.size.z / rows;

        List<Rect> cells = new List<Rect>(cols * rows);
        for (int x = 0; x < cols; x++)
        {
            for (int z = 0; z < rows; z++)
            {
                float minX = mapBounds.min.x + x * cellWidth;
                float minZ = mapBounds.min.z + z * cellDepth;
                cells.Add(new Rect(minX, minZ, cellWidth, cellDepth));
            }
        }

        // Shuffle cell order so extra cells don't bias one corner of the map
        Shuffle(cells);

        // 3. First pass: try placing 1 item per grid cell for maximum even distribution
        int cellIndex = 0;
        while (spawnedPositions.Count < targetCount && cellIndex < cells.Count)
        {
            Rect cell = cells[cellIndex++];
            if (TryFindValidPointInRect(cell, mapBounds, 35, out Vector3 validPos))
            {
                SpawnWeightedItemAt(validPos);
                spawnedPositions.Add(validPos);
            }
        }

        // 4. Fallback pass: if some cells had no walkable floor (solid walls), fill remaining count anywhere valid
        int globalAttempts = 0;
        int maxGlobalAttempts = targetCount * 40;
        Rect fullRect = new Rect(mapBounds.min.x, mapBounds.min.z, mapBounds.size.x, mapBounds.size.z);

        while (spawnedPositions.Count < targetCount && globalAttempts < maxGlobalAttempts)
        {
            globalAttempts++;
            if (TryFindValidPointInRect(fullRect, mapBounds, 1, out Vector3 validPos))
            {
                SpawnWeightedItemAt(validPos);
                spawnedPositions.Add(validPos);
            }
        }

        Debug.Log($"[Spawner] Spawned {spawnedPositions.Count}/{targetCount} items evenly across the factory.");
    }

    private bool TryFindValidPointInRect(Rect rect, Bounds mapBounds, int attempts, out Vector3 result)
    {
        for (int i = 0; i < attempts; i++)
        {
            float randX = Random.Range(rect.xMin, rect.xMax);
            float randZ = Random.Range(rect.yMin, rect.yMax);
            Vector3 sampleOrigin = new Vector3(randX, mapBounds.center.y, randZ);

            // Snap to walkable NavMesh within a tight radius so it stays inside this grid cell
            float snapRadius = Mathf.Max(rect.width, rect.height) * 0.6f;
            if (!NavMesh.SamplePosition(sampleOrigin, out NavMeshHit hit, snapRadius, NavMesh.AllAreas))
                continue;

            Vector3 candidate = hit.position;

            // Reject if inside Boss Room or any excluded zone
            if (IsInsideExcludedZone(candidate))
                continue;

            // Reject if too close to walls (check raised above the floor so floor doesn't trigger)
            Vector3 clearanceCenter = candidate + Vector3.up * (wallClearanceRadius + 0.15f);
            if (Physics.CheckSphere(clearanceCenter, wallClearanceRadius, ~0, QueryTriggerInteraction.Ignore))
                continue;

            // Reject if too close to another spawned item
            bool tooClose = false;
            for (int j = 0; j < spawnedPositions.Count; j++)
            {
                if (Vector3.Distance(candidate, spawnedPositions[j]) < minDistanceBetweenItems)
                {
                    tooClose = true;
                    break;
                }
            }
            if (tooClose) continue;

            result = candidate + Vector3.up * spawnHeightOffset;
            return true;
        }

        result = Vector3.zero;
        return false;
    }

    private bool IsInsideExcludedZone(Vector3 point)
    {
        for (int i = 0; i < excludedZones.Count; i++)
        {
            Collider zone = excludedZones[i];
            if (zone == null) continue;

            // ClosestPoint returns the exact point itself if inside a convex/box collider
            Vector3 closest = zone.ClosestPoint(point);
            if (Vector3.SqrMagnitude(closest - point) < 0.001f)
                return true;
        }
        return false;
    }

    private void SpawnWeightedItemAt(Vector3 position)
    {
        int totalWeight = 0;
        for (int i = 0; i < itemsToSpawn.Count; i++)
            totalWeight += Mathf.Max(0, itemsToSpawn[i].weight);

        if (totalWeight <= 0) return;

        int roll = Random.Range(0, totalWeight);
        int cumulative = 0;

        for (int i = 0; i < itemsToSpawn.Count; i++)
        {
            cumulative += Mathf.Max(0, itemsToSpawn[i].weight);
            if (roll < cumulative && itemsToSpawn[i].prefab != null)
            {
                Quaternion randomYaw = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
                Instantiate(itemsToSpawn[i].prefab, position, randomYaw, transform);
                return;
            }
        }
    }

    private Bounds GetSpawnBounds()
    {
        if (customSpawnArea != null)
            return customSpawnArea.bounds;

        NavMeshTriangulation navData = NavMesh.CalculateTriangulation();
        if (navData.vertices == null || navData.vertices.Length == 0)
            return new Bounds(transform.position, new Vector3(50f, 10f, 50f));

        Bounds b = new Bounds(navData.vertices[0], Vector3.zero);
        for (int i = 1; i < navData.vertices.Length; i++)
            b.Encapsulate(navData.vertices[i]);

        return b;
    }

    private void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}