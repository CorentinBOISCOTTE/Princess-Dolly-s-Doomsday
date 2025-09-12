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
    
    private GameManager mGameManager;

    private GameManager m_gameManager
    {
        get
        {
            if (!mGameManager)
                mGameManager = GameManager.Instance;
            return mGameManager;
        }
    }
    void Start()
    {
        
    }

    void Update()
    {
        if (!m_gameManager.IsPlaying && !m_hasWaveStarted && !m_allEnemiesDead)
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
        if (!m_gameManager.IsPlaying && !m_hasWaveStarted && !m_allEnemiesDead)
            return;
        
        m_enemies = enemies;
        m_count = count;

        m_hasFinishedSpawning = false;
        m_allEnemiesDead = false;
        m_hasWaveStarted = true;

        StartCoroutine(SpawnRoutine());
    }
    
    private IEnumerator SpawnRoutine()
    {
        for (int i = 0; i < m_count; i++)
        {
            GameObject prefab = GetRandomEnemyPrefab(m_enemies);
            if (prefab)
            {
                GameObject spawner = m_spawners[Random.Range(0, m_spawners.Count)];
                GameObject enemyObj = Instantiate(prefab, spawner.transform.position, Quaternion.identity);

                EnemyBase enemy = enemyObj.GetComponent<EnemyBase>();
                if (enemy)
                    m_aliveEnemies.Add(enemy);
            }

            yield return new WaitForSeconds(m_timeBetweenSpawns);
        }

        m_hasFinishedSpawning = true;
    }
    
    private GameObject GetRandomEnemyPrefab(Dictionary<GameObject, int> pool)
    {
        int totalWeight = 0;
        foreach (KeyValuePair<GameObject, int> kvp in pool)
            totalWeight += kvp.Value;

        int rand = Random.Range(0, totalWeight);
        foreach (KeyValuePair<GameObject, int> kvp in pool)
        {
            if (rand < kvp.Value)
                return kvp.Key;
            rand -= kvp.Value;
        }

        return null;
    }
}
