using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class EnemySpawnManager : MonoBehaviour
{
    List<EnemyStats> enemyStats = new List<EnemyStats>();
    public static Dictionary<EnemyType, EnemyStats> enemyDataMap = new Dictionary<EnemyType, EnemyStats>();
    [SerializeField] private GameObject[] spawnPoints;
    [SerializeField] private GameObject enemy;
    [SerializeField] private float spawnDelay;
    private List<GameObject> enemies = new List<GameObject>();

    IEnumerator SpawnEnemies()
    {
        while (true)
        {
            for (int i=0; i < spawnPoints.Length; i++)
            {
                Transform spawnPoint = spawnPoints[i].transform;
                GameObject newEnemy = Instantiate(enemy, spawnPoint.position, spawnPoint.rotation);
                enemies.Add(newEnemy);
                yield return new WaitForSeconds(spawnDelay);
            }
        }
    }

    private void Update()
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i] == null)
            {
                enemies.Remove(enemies[i]);
            }
        }
    }

    private void Awake()
    {
        enemyDataMap.Clear();

        string path = Path.Combine(Application.streamingAssetsPath, "EnemyStats.csv");
        enemyStats = EnemyCsvReader.Read("Assets/StreamingAssets/EnemyStats.csv");

        for (int i=0; i<enemyStats.Count; i++)
        {
            enemyDataMap.Add(enemyStats[i].EnemyType, enemyStats[i]);
        }
    }

    private void Start()
    {
        StartCoroutine(SpawnEnemies());
    }
}
