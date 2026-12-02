using UnityEngine;
using System.Collections;

public class PowerUpSpawner : MonoBehaviour
{
    public GameObject healthPowerUp;
    public GameObject shieldPowerUp;
    public GameObject multiPowerUp;
    public GameObject damagePowerUp;

    public float minX = -7f;
    public float maxX = 7f;
    public float spawnY = 6f;

    public float minDelay = 8f;
    public float maxDelay = 15f;

    void Start()
    {
        StartCoroutine(SpawnPowerUps());
    }

    IEnumerator SpawnPowerUps()
    {
        while (true)
        {
            float delay = Random.Range(minDelay, maxDelay);

            yield return new WaitForSeconds(delay);

            SpawnPowerUp();
        }
    }

    void SpawnPowerUp()
    {
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition =
            new Vector3(randomX, spawnY, 0);

        int randomPowerUp = Random.Range(0, 4);

        if (randomPowerUp == 0)
        {
            Instantiate(
                healthPowerUp,
                spawnPosition,
                Quaternion.identity
            );
        }
        else if (randomPowerUp == 1)
        {
            Instantiate(
                shieldPowerUp,
                spawnPosition,
                Quaternion.identity
            );
        }
        else if (randomPowerUp == 2)
        {
            Instantiate(
                multiPowerUp,
                spawnPosition,
                Quaternion.identity
            );
        }
        else
        {
            Instantiate(
                damagePowerUp,
                spawnPosition,
                Quaternion.identity
            );
        }
    }
}