using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.UI;

public class AiManager : MonoBehaviour
{
    
    /* Parameters
     * Base low wave number of enemy : 
     * Base medium wave number of enemy :
     * Base hard wave number of enemy :
     * Pourcentage of increase of difficulty (number of enemies)
     */
    enum WaveIntensity
    {
        Low = 0,
        Medium = 1,
        Hard = 2
    }
    public enum SpawnZone
    {
        Zone1 = 0,
        Zone2 = 1,
        Zone3 = 2,
        NonSpawnableZone = 3,
    }
    
    
    [Header("Basic Settings")]
    [SerializeField] private NavMeshSurface m_surface;
    [SerializeField] private PlayerController m_player;

    [Header("Enemies Prefabs")]
    [SerializeField] private GameObject m_enemySmallFighterPrefab;
    [SerializeField] private GameObject m_enemyFighterPrefab;
    [SerializeField] private GameObject m_enemyBigFighterPrefab;
    [SerializeField] private GameObject m_enemyDistancePrefab;
    [SerializeField] private GameObject m_enemyBuffDistancePrefab;
    
    [Header("Wave Settings")]
    [SerializeField] private TriggerDispatcher m_zone1TriggerDispatcher;
    [SerializeField] private TriggerDispatcher m_zone2TriggerDispatcher;
    [SerializeField] private TriggerDispatcher m_zone3TriggerDispatcher;
    [SerializeField] private TriggerDispatcher m_nonSpawnableZoneTriggerDispatcher;
    [SerializeField] private int m_enemiesPerZone = 10;
    [SerializeField] private float m_timeBetweenWaves = 2.5f;
    
    [SerializeField] private Zone m_zone1;
    [SerializeField] private Zone m_zone2;
    [SerializeField] private Zone m_zone3;
    [SerializeField] private Zone m_nonSpawnableZone;
    [SerializeField] private WaveIntensity[] m_waveIntensityOrder = new WaveIntensity[7];
    
    private int finishedZones = 0;
    
    
    // Wave & enemies managment
    private int m_currentWave = 0;
    private WaveIntensity m_currentWaveIntensity;
    private List<EnemyBase> m_currentEnemies;

    private List<Dictionary<GameObject, int>> m_beforeThirdLevelEnemies;
    private List<Dictionary<GameObject, int>> m_afterThirdLevelEnemies;

    private bool m_canLaunchNewWave = true;
    
    // Zone managment
    private Zone m_currentPlayerZone;
    private List<Zone> m_activeSpawnZones;
    private List<Zone> m_allZones;

    private int m_secondLevel = 15;
    private int m_thirdLevel = 30;
    
    private const string m_playerDetectionTag = "Player";
    
    private static AiManager m_instance;
    public static AiManager Get => m_instance;
    private void Awake()
    {
        // Singleton init
        if (m_instance != null)
        {
            Destroy(this);
            return;
        }
        m_instance = this;
    }
    private void Start()
    {
        if (m_surface == null)
        {
            m_surface = FindObjectOfType<NavMeshSurface>();
        }

        if (m_player == null)
        {
            m_player = FindObjectOfType<PlayerController>();
        }
        
        Collider playerCollider = m_player.GetComponent<Collider>();
        if (m_zone1.GetComponent<Collider>().bounds.Contains(m_player.transform.position))
            OnZone1TriggerEnter(playerCollider);
        else if (m_zone2.GetComponent<Collider>().bounds.Contains(m_player.transform.position))
            OnZone2TriggerEnter(playerCollider);
        else if (m_zone3.GetComponent<Collider>().bounds.Contains(m_player.transform.position))
            OnZone3TriggerEnter(playerCollider);
        else
            m_currentPlayerZone = m_nonSpawnableZone;

        m_currentEnemies = new List<EnemyBase>(); 
        m_activeSpawnZones = new List<Zone>();
        m_allZones = new List<Zone>(){m_zone1, m_zone2, m_zone3};
        
        m_zone1TriggerDispatcher.OnEnter += OnZone1TriggerEnter;
        m_zone1TriggerDispatcher.OnExit += OnZoneTriggerExit;
        
        m_zone2TriggerDispatcher.OnEnter += OnZone2TriggerEnter;
        m_zone2TriggerDispatcher.OnExit += OnZoneTriggerExit;
        
        m_zone3TriggerDispatcher.OnEnter += OnZone3TriggerEnter;
        m_zone3TriggerDispatcher.OnExit += OnZoneTriggerExit;
        
        m_nonSpawnableZoneTriggerDispatcher.OnEnter += OnNonSpawnableZoneTriggerEnter;

        m_beforeThirdLevelEnemies = new List<Dictionary<GameObject, int>>()
        {
            new Dictionary<GameObject, int>()
            {
                { m_enemyBigFighterPrefab, 30 },
                {m_enemyFighterPrefab, 60},
                {m_enemySmallFighterPrefab, 10}
            },
            new Dictionary<GameObject, int>()
            {
                { m_enemyBigFighterPrefab, 20 },
                {m_enemyDistancePrefab, 10},
                {m_enemyFighterPrefab, 50},
                {m_enemySmallFighterPrefab, 20}
            },
            new Dictionary<GameObject, int>()
            {
                { m_enemyBigFighterPrefab, 25 },
                {m_enemyDistancePrefab, 15},
                {m_enemySmallFighterPrefab, 20},
                {m_enemyFighterPrefab, 20},
                {m_enemyBuffDistancePrefab, 20}
            }
        };
        
        m_afterThirdLevelEnemies = new List<Dictionary<GameObject, int>>()
        {
            new Dictionary<GameObject, int>()
            {
                { m_enemyBigFighterPrefab, 30 },
                {m_enemyFighterPrefab, 60},
                {m_enemySmallFighterPrefab, 10}
            },
            new Dictionary<GameObject, int>()
            {
                { m_enemyBigFighterPrefab, 20 },
                {m_enemyDistancePrefab, 10},
                {m_enemyFighterPrefab, 40},
                {m_enemySmallFighterPrefab, 20},
                {m_enemyBuffDistancePrefab, 10}
            },
            new Dictionary<GameObject, int>()
            {
                { m_enemyBigFighterPrefab, 20 },
                {m_enemyDistancePrefab, 20},
                {m_enemyFighterPrefab, 15},
                {m_enemySmallFighterPrefab, 20},
                {m_enemyBuffDistancePrefab, 25}
            }
        };
        m_canLaunchNewWave = true;
    }

    private void OnDestroy()
    {
        m_zone1TriggerDispatcher.OnEnter -= OnZone1TriggerEnter;
        m_zone1TriggerDispatcher.OnExit -= OnZoneTriggerExit;
        
        m_zone2TriggerDispatcher.OnEnter -= OnZone2TriggerEnter;
        m_zone2TriggerDispatcher.OnExit -= OnZoneTriggerExit;
        
        m_zone3TriggerDispatcher.OnEnter -= OnZone3TriggerEnter;
        m_zone3TriggerDispatcher.OnExit -= OnZoneTriggerExit;
        
        m_nonSpawnableZoneTriggerDispatcher.OnEnter -= OnNonSpawnableZoneTriggerEnter;
    }

    // Update is called once per frame
    private void Update()
    {
        if (!m_canLaunchNewWave)
        {
            CheckZones();
            Debug.Log("Enemies Remaining");
        }

        if (m_canLaunchNewWave && m_currentPlayerZone != m_nonSpawnableZone)
        {
            LaunchNewWave();
            m_canLaunchNewWave = false;
            finishedZones = 0;
        }
    }

    private void LaunchNewWave()
    {
        m_currentWave++;
        
        SetActiveSpawnZone();
        
        m_currentWaveIntensity = m_waveIntensityOrder[(m_currentWave - 1) % m_waveIntensityOrder.Length];
        
        List<Dictionary<GameObject, int>> enemyPools = m_currentWave > m_thirdLevel 
            ? m_afterThirdLevelEnemies 
            : m_beforeThirdLevelEnemies;
        
        Dictionary<GameObject, int> enemyPool = enemyPools[(int)m_currentWaveIntensity];
        // Seem good till here
        
        
        foreach (Zone zone in m_activeSpawnZones)
        {
            zone.SpawnWave(enemyPool, m_enemiesPerZone);
        }
    }

    private void CheckZones()
    {
        foreach (Zone zone in m_activeSpawnZones)
        {
            if (zone.GetAllEnemiesDead && zone.GetHasFinishedSpawning)
                finishedZones++;
        }

        if (finishedZones == m_activeSpawnZones.Count)
            StartCoroutine(LaunchWaveRoutine());
    }
    
    private IEnumerator LaunchWaveRoutine()
    {
        yield return new WaitForSeconds(m_timeBetweenWaves);
        m_canLaunchNewWave = true;
        
    }

    private void SetActiveSpawnZone()
    {
        if (m_currentWave <= m_secondLevel)
        {
            m_activeSpawnZones.Clear();
            m_activeSpawnZones.Add(m_currentPlayerZone);
        }
        else if (m_currentWave > m_secondLevel && m_currentWave <= m_thirdLevel)
        {
            m_activeSpawnZones.Clear();
            m_activeSpawnZones.Add(m_currentPlayerZone);

            List<Zone> availableZones = new List<Zone>(m_allZones);
            availableZones.Remove(m_currentPlayerZone);

            Zone randomZone = availableZones[Random.Range(0, availableZones.Count)];
            m_activeSpawnZones.Add(randomZone);
        }
        else if (m_currentWave > m_thirdLevel)
        {
            m_activeSpawnZones.Clear();
            m_activeSpawnZones.AddRange(m_allZones);
        }
    }
    
    #region ZoneDetection
    private void OnZone1TriggerEnter(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_currentPlayerZone = m_zone1;
        }
    }
    
    private void OnZone2TriggerEnter(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_currentPlayerZone = m_zone2;
        }
    }
    
    private void OnZone3TriggerEnter(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_currentPlayerZone = m_zone3;
        }
    }
    
    private void OnZoneTriggerExit(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_currentPlayerZone = m_nonSpawnableZone;
        }
    }
    
    private void OnNonSpawnableZoneTriggerEnter(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_currentPlayerZone = m_nonSpawnableZone;
        }
    }
    #endregion
    
}
