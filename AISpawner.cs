using UnityEngine;
using UnityEngine.AI; // Required for NavMesh functionality

public class AISpawner : MonoBehaviour
{
    public int AICount = 3;
    public GameObject AIObject;

    [Header("Spawn Area")]
    // Define the boundaries of the spawn area
    public Vector3 spawnAreaMin = new Vector3(-82.978f, 0, -82.978f);
    public Vector3 spawnAreaMax = new Vector3(82.978f, 0, 82.978f);
    
    [Header("Safety Checks")]
    // Maximum attempts before giving up on a spawn position
    public int maxSpawnAttempts = 20; 
    public float overlapCheckSize = 1.0f; // Size of the box used to check for overlap
    public LayerMask obstacleMask; // Mask to check against (e.g., 'Default', 'Buildings')

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 1. Check for AIObject validity
        if (AIObject == null)
        {
            Debug.LogError("AIObject not assigned in the Inspector on " + gameObject.name);
            return;
        }

        for (int i = 0; i < AICount; i++)
        {
            Vector3 spawnPos;
            
            // Attempt to find a valid position
            if (TryGetRandomNavMeshPosition(out spawnPos))
            {
                // Instantiate the AI at the found, valid position
                var ai = Instantiate(AIObject, spawnPos, Quaternion.identity);
                
                // Set the AI's rotation to look toward the center (Vector3.zero)
                // We only adjust rotation on the Y-axis to prevent the car from tilting up/down.
                Vector3 lookTarget = Vector3.zero;
                lookTarget.y = ai.transform.position.y; // Match Y height to keep rotation flat
                ai.transform.LookAt(lookTarget);

                Debug.Log($"Successfully spawned AI #{i + 1} at {spawnPos}");
            }
            else
            {
                Debug.LogWarning($"Failed to find a valid spawn position for AI #{i + 1} after {maxSpawnAttempts} attempts.");
            }
        }
    }

    /// <summary>
    /// Attempts to find a random position on the baked NavMesh within the defined area.
    /// Uses NavMesh.SamplePosition for reliability and OverlapBox for non-overlapping spawns.
    /// </summary>
    /// <param name="resultPosition">The found valid position.</param>
    /// <returns>True if a position was found within max attempts, false otherwise.</returns>
    bool TryGetRandomNavMeshPosition(out Vector3 resultPosition)
    {
        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            // 1. Generate a random point within the defined bounds
            float randomX = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
            float randomZ = Random.Range(spawnAreaMin.z, spawnAreaMax.z);
            Vector3 randomPoint = new Vector3(randomX, 5f, randomZ); // Start high in the Y to raycast down

            NavMeshHit hit;
            // 2. Sample the NavMesh to find the closest valid point on the surface
            if (NavMesh.SamplePosition(randomPoint, out hit, 10f, NavMesh.AllAreas))
            {
                Vector3 navMeshPos = hit.position;
                
                // 3. Check for overlap with existing objects (like other cars or buildings)
                // Using the car's general size for the check
                Collider[] colliders = Physics.OverlapBox(
                    navMeshPos, 
                    new Vector3(overlapCheckSize, 0.5f, overlapCheckSize), 
                    Quaternion.identity, 
                    obstacleMask
                );

                // If no colliders are found, this is a valid position
                if (colliders.Length == 0)
                {
                    resultPosition = navMeshPos;
                    return true;
                }
            }
        }

        resultPosition = Vector3.zero;
        return false;
    }
}