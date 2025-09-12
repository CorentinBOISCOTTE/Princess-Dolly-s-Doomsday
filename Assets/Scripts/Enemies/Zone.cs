using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Zone : MonoBehaviour
{
    [SerializeField] private List<GameObject> m_spawners = new List<GameObject>();
    [SerializeField] private float m_timeBetweenSpawns = 1f;
    
    private bool m_hasFinishedSpawning = false;
    private bool m_allEnemiesDead = false;
    private bool m_hasWaveStarted = false;
    private List<EnemyBase> m_aliveEnemies = new List<EnemyBase>();
    private Dictionary<GameObject, int> m_enemies = new Dictionary<GameObject, int>();
    private int m_count;
    
    public bool GetHasFinishedSpawning => m_hasFinishedSpawning;
    public bool GetAllEnemiesDead => m_allEnemiesDead;

    private void Update()
    {
        if (!GameManager.Instance.IsPlaying || !m_hasWaveStarted || !m_allEnemiesDead)
            return;

        for (int i = m_aliveEnemies.Count - 1; i >= 0; i--)
        {
            EnemyBase e = m_aliveEnemies[i];
        
            if (!e || e.GetState() == EnemyBase.State.Dead)
            {
                if (e) 
                    Destroy(e.gameObject);

                m_aliveEnemies.RemoveAt(i);
            }
        }

        if (m_aliveEnemies.Count <= 0 && m_hasFinishedSpawning)
        {
            m_allEnemiesDead = true;
            m_hasWaveStarted = false;
        }
    }

    public void SpawnWave(Dictionary<GameObject, int> enemies, int count)
    {
        //if (!GameManager.Instance.IsPlaying && m_hasWaveStarted || !m_allEnemiesDead)
        //    return;
        
        m_enemies = enemies;
        m_count = count;

        m_hasFinishedSpawning = false;
        m_allEnemiesDead = false;
        m_hasWaveStarted = true;

        StartCoroutine(SpawnRoutine());
    }
    
    private IEnumerator SpawnRoutine()
    {
        List<GameObject> spawnList = BuildEnemyList(m_enemies, m_count);

        foreach (GameObject prefab in spawnList)
        {
            GameObject spawner = m_spawners[Random.Range(0, m_spawners.Count)];
            GameObject enemyObj = Instantiate(prefab, spawner.transform.position, Quaternion.identity);

            EnemyBase enemy = enemyObj.GetComponent<EnemyBase>();
            if (enemy)
                m_aliveEnemies.Add(enemy);

            yield return new WaitForSeconds(m_timeBetweenSpawns);
        }

        m_hasFinishedSpawning = true;
    }
    
    
    private List<GameObject> BuildEnemyList(Dictionary<GameObject, int> pool, int totalCount)
    {
        List<GameObject> result = new List<GameObject>();
        
        int totalWeight = pool.Values.Sum();
        int currentCount = 0;

        foreach (KeyValuePair<GameObject, int> kvp in pool)
        {
            int amount = Mathf.RoundToInt((kvp.Value / (float)totalWeight) * totalCount);
            currentCount += amount;

            for (int i = 0; i < amount; i++)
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

        for (int i = 0; i < result.Count; i++)
        {
            GameObject temp = result[i];
            int randIndex = Random.Range(i, result.Count);
            result[i] = result[randIndex];
            result[randIndex] = temp;
        }

        return result;
    }
}