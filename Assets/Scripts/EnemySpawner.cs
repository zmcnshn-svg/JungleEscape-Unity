using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private int enemyCount = 5;
    [SerializeField] private float spawnDelay = 3f;

    [SerializeField] private Vector2 minSpawnPosition = new Vector2(-3f, -1.5f);
    [SerializeField] private Vector2 maxSpawnPosition = new Vector2(3f, 1.7f);

    [Header("Safety Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private LayerMask obstacleLayer;

    [SerializeField] private float minDistanceFromPlayer = 2f;
    [SerializeField] private float minDistanceBetweenEnemies = 1.2f;
    [SerializeField] private float spawnCheckRadius = 0.45f;
    [SerializeField] private int maxSpawnAttempts = 50;

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        LevelManager levelManager = FindFirstObjectByType<LevelManager>();

        if (levelManager != null)
        {
            levelManager.SetRemainingEnemies(enemyCount);
        }

        StartCoroutine(SpawnEnemiesWithDelay());
    }

    private IEnumerator SpawnEnemiesWithDelay()
    {
        if (enemyPrefab == null)
        {
            Debug.LogWarning("Enemy prefab is missing!");
            yield break;
        }

        for (int i = 0; i < enemyCount; i++)
        {
            Vector2 spawnPosition = GetValidSpawnPosition();

            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

            Debug.Log("Enemy spawned: " + (i + 1));

            yield return new WaitForSeconds(spawnDelay);
        }
    }

    private Vector2 GetValidSpawnPosition()
    {
        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            Vector2 randomPosition = new Vector2(
                Random.Range(minSpawnPosition.x, maxSpawnPosition.x),
                Random.Range(minSpawnPosition.y, maxSpawnPosition.y)
            );

            if (IsValidSpawnPosition(randomPosition))
            {
                return randomPosition;
            }
        }

        Debug.LogWarning("Could not find a valid spawn position. Using fallback position.");

        return transform.position;
    }

    private bool IsValidSpawnPosition(Vector2 position)
    {
        if (player != null)
        {
            float distanceToPlayer = Vector2.Distance(position, player.position);

            if (distanceToPlayer < minDistanceFromPlayer)
            {
                return false;
            }
        }

        bool isOnObstacle = Physics2D.OverlapCircle(
            position,
            spawnCheckRadius,
            obstacleLayer
        );

        if (isOnObstacle)
        {
            return false;
        }

        EnemyHealth[] existingEnemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);

        foreach (EnemyHealth enemy in existingEnemies)
        {
            float distanceToEnemy = Vector2.Distance(position, enemy.transform.position);

            if (distanceToEnemy < minDistanceBetweenEnemies)
            {
                return false;
            }
        }

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(
            (minSpawnPosition + maxSpawnPosition) / 2f,
            maxSpawnPosition - minSpawnPosition
        );
    }
}