using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;

    public float spawnInterval = 5f;
    public float arenaWidth = 20f;
    public float arenaLength = 20f;
    public float spawnHeight = 1f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0;
        }
    }

    private void SpawnEnemy()
    {
        int randomEnemy = Random.Range(0, enemyPrefabs.Length);

        Vector3 spawnPosition = GetRandomPosition();

        Instantiate(
            enemyPrefabs[randomEnemy],
            spawnPosition,
            Quaternion.identity
        );
    }

    private Vector3 GetRandomPosition()
    {
        float x = Random.Range(-arenaWidth / 2, arenaWidth / 2);
        float z = Random.Range(-arenaLength / 2, arenaLength / 2);

        return transform.position + new Vector3(x, spawnHeight, z);
    }
}