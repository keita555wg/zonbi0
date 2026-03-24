using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;
    private bool spawned = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!spawned && collision.CompareTag("Player"))
        {
            Instantiate(zombiePrefab, transform.position, Quaternion.identity);
            spawned = true;
        }
    }
}