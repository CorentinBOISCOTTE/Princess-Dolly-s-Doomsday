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
    
    [SerializeField] private List<Spawner> m_zone1Spawners;
    [SerializeField] private List<Spawner> m_zone2Spawners;
    [SerializeField] private List<Spawner> m_zone3Spawners;
    [SerializeField] private List<Spawner> m_nonSpawnableZoneSpawners;
    
    private int m_currentWave = 1;
    private SpawnZone m_currentPlayerZone = SpawnZone.NonSpawnableZone;
    private List<EnemyBase> m_currentEnemies;
    
    
    private const string m_playerDetectionTag = "Player";
    
    private WaveIntensity[] m_waveIntensityOrder = new WaveIntensity[6] { WaveIntensity.Medium, 
                                                                          WaveIntensity.Medium, 
                                                                          WaveIntensity.Low, 
                                                                          WaveIntensity.Medium, 
                                                                          WaveIntensity.Low, 
                                                                          WaveIntensity.Hard };
    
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
        
        m_zone1TriggerDispatcher.OnEnter += OnZone1TriggerEnter;
        m_zone1TriggerDispatcher.OnExit += OnZoneTriggerExit;
        
        m_zone2TriggerDispatcher.OnEnter += OnZone2TriggerEnter;
        m_zone2TriggerDispatcher.OnExit += OnZoneTriggerExit;
        
        m_zone3TriggerDispatcher.OnEnter += OnZone3TriggerEnter;
        m_zone3TriggerDispatcher.OnExit += OnZoneTriggerExit;
        
        m_nonSpawnableZoneTriggerDispatcher.OnEnter += OnNonSpawnableZoneTriggerEnter;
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
        Debug.Log(m_currentWave);
        if (Input.GetKeyDown(KeyCode.T))
        {
            m_currentWave++;
            if (m_currentWave <= 15)
            {
                
            }
            else if (m_currentWave > 15 && m_currentWave <= 30)
            {
                
            }
            else
            {
                
            }
        }
    }
    
    #region ZoneDetection
    private void OnZone1TriggerEnter(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_currentPlayerZone = SpawnZone.Zone1;
        }
    }
    
    private void OnZone2TriggerEnter(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_currentPlayerZone = SpawnZone.Zone2;
        }
    }
    
    private void OnZone3TriggerEnter(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_currentPlayerZone = SpawnZone.Zone3;
        }
    }
    
    private void OnZoneTriggerExit(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_currentPlayerZone = SpawnZone.NonSpawnableZone;
        }
    }
    
    private void OnNonSpawnableZoneTriggerEnter(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_currentPlayerZone = SpawnZone.NonSpawnableZone;
        }
    }
    #endregion
    
}
