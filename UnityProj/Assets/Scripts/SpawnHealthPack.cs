using UnityEngine;

public class SpawnHealthPack : MonoBehaviour
{
    public GameObject healthPackPrefab;
    public float spawnRangeX;
    public float spawnRangeY;

    private PlayerHealth playerHealth;
    private GameObject currentHealthPack;

    // These allow the game script to see the player's health and if there are any Health Packs spawned.

    void Start()
    {
        playerHealth = GameObject.FindGameObjectWithTag("Player")
            .GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (playerHealth.health < 100 && currentHealthPack == null)
        {
            GameObject[] existingHealthPacks =
                GameObject.FindGameObjectsWithTag("HealthPack");

            if (existingHealthPacks.Length == 0)

                // Length sees how many health packs exist.
            {

                Spawn();

                // Currently spawns immediately if player's health is less than 100. 
                
            }
        }
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position
            + new Vector3(randomX, randomY, 0f);

        currentHealthPack = Instantiate(
            healthPackPrefab,
            spawnPosition,
            Quaternion.identity
        );
    }
}