using UnityEngine;

public class SpawnStopper : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public SpawnEnemy spawner;

    // This allows the script to reference the SpawnEnemy.cs script. 
        
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            spawner.isSpawning = false;

            Destroy(gameObject);

            // Stops the spawner and destroys the object so the player knows it worked.
        }
    }

 }
