using UnityEngine;
using System.Collections;

public class HealthPackSpawner : MonoBehaviour
{
    public GameObject healthPackPrefab;

    // How far from the spawner a pack can appear (same idea as SpawnEnemy)
    public float spawnRangeX = 8f;
    public float spawnRangeY = 4f;

    // Random wait between spawns, in seconds
    public float minSpawnTime = 3f;
    public float maxSpawnTime = 7f;

    // Most packs allowed on the map at once
    public int maxHealthPacks = 3;

    public bool isSpawning = true;

    void Start()
    {
        StartCoroutine(SpawnHealthPacks());
    }

    IEnumerator SpawnHealthPacks()
    {
        while (isSpawning == true)
        {
            // Wait a random amount of time
            yield return new WaitForSeconds(Random.Range(minSpawnTime, maxSpawnTime));

            // Only spawn if there's room for another pack
            if (transform.childCount < maxHealthPacks)
            {
                Spawn();
            }
        }
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        // Spawned as a child of this object so we can count how many exist
        Instantiate(healthPackPrefab, spawnPosition, Quaternion.identity, transform);
    }

    // Draws the spawn area as a green box in the Scene view
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector3(spawnRangeX * 2f, spawnRangeY * 2f, 0f));
    }
}
