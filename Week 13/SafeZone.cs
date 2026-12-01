using UnityEngine;

public class SafeZone : MonoBehaviour
{
    public SpawnEnemy spawner;

    void OnTriggerEnter2D(Collider2D other)
    {
        spawner.isSpawning = false;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        spawner.isSpawning = true;
    }
}
