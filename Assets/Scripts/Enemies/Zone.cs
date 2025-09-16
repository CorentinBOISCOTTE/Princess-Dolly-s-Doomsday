using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class Zone : MonoBehaviour
{
    [SerializeField] private AiManager m_aiManager;
    [SerializeField] private List<GameObject> m_spawners = new();
    [SerializeField] private float m_timeBetweenSpawns = 1f;

    private List<EnemyBase> m_aliveEnemies = new();
    private Dictionary<GameObject, int> m_enemies = new();
    private int m_count;
    private bool m_isSpawning = false;
    
    public bool HasFinishedSpawning { get; private set; }
    public bool AreAllEnemiesDead => HasFinishedSpawning && m_aliveEnemies.Count == 0;


    private void Awake()
    {
        if (!m_aiManager)
            m_aiManager = FindFirstObjectByType<AiManager>();
    }


    private void LateUpdate()
    {
        if (!GameManager.Instance.IsPlaying)
            return;

        for (int i = m_aliveEnemies.Count - 1; i >= 0; --i)
        {
            EnemyBase e = m_aliveEnemies[i];

            if (e && e.GetState() != EnemyBase.State.Dead)
                continue;
            
            if (e) 
                Destroy(e.gameObject);

            m_aliveEnemies.RemoveAt(i);
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;
        
        m_aiManager?.SetCurrentZone(this);
    }
    

    public void SpawnWave(Dictionary<GameObject, int> enemies, int count)
    {
        if (m_isSpawning)
            return;
        
        m_isSpawning = true;
        
        m_enemies = enemies;
        m_count = count;

        HasFinishedSpawning = false;

        StartCoroutine(SpawnRoutine());
    }
    
    
    private IEnumerator SpawnRoutine()
    {
        List<GameObject> spawnList = BuildEnemyList(m_enemies, m_count);

        foreach (GameObject prefab in spawnList)
        {
            GameObject spawner = m_spawners[Random.Range(0, m_spawners.Count)];
            GameObject enemyObj = Instantiate(prefab, spawner.transform.position, Quaternion.identity);

            enemyObj.TryGetComponent(out EnemyBase enemy);
            if (enemy)
                m_aliveEnemies.Add(enemy);

            yield return new WaitForSeconds(m_timeBetweenSpawns);
        }
        HasFinishedSpawning = true;
        m_isSpawning = false;
    }
    
    
    private List<GameObject> BuildEnemyList(Dictionary<GameObject, int> pool, int totalCount)
    {
        List<GameObject> result = new();
        int totalWeight = pool.Values.Sum();

        foreach (KeyValuePair<GameObject, int> kvp in pool)
        {
            int amount = Mathf.RoundToInt((kvp.Value / (float)totalWeight) * totalCount);

            for (int i = 0; i < amount; ++i)
                result.Add(kvp.Key);
        }

        
        while (result.Count < totalCount)
        {
            result.Add(pool.Keys.First());
        }
        
        
        while (result.Count > totalCount)
        {
            result.RemoveAt(result.Count - 1);
        }

        
        for (int i = 0; i < result.Count; ++i)
        {
            GameObject temp = result[i];
            int randIndex = Random.Range(i, result.Count);
            result[i] = result[randIndex];
            result[randIndex] = temp;
        }

        return result;
    }
}