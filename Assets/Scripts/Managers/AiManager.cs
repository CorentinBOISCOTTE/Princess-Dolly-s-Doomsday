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
    
    [SerializeField] private Zone m_zone1;
    [SerializeField] private Zone m_zone2;
    [SerializeField] private Zone m_zone3;
    [SerializeField] private Zone m_nonSpawnableZone;
    
    // Wave & enemies managment
    private int m_currentWave = 1;
    private List<EnemyBase> m_currentEnemies;
    
    // Zone managment
    private Zone m_currentPlayerZone;
    private List<Zone> m_activeSpawnZones;
    private List<Zone> m_allZones;
    
    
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
        if (Input.GetKeyDown(KeyCode.T) && m_currentPlayerZone != m_nonSpawnableZone)
        {
            m_currentWave++;
            if (m_currentWave <= 15)
            {
                m_activeSpawnZones.Clear();
                m_activeSpawnZones.Add(m_currentPlayerZone);
            }
            else if (m_currentWave > 15 && m_currentWave <= 30)
            {
                m_activeSpawnZones.Clear();
                m_activeSpawnZones.Add(m_currentPlayerZone);

                List<Zone> availableZones = new List<Zone>(m_allZones);
                availableZones.Remove(m_currentPlayerZone);

                Zone randomZone = availableZones[Random.Range(0, availableZones.Count)];
                m_activeSpawnZones.Add(randomZone);
            }
            else if (m_currentWave > 30)
            {
                m_activeSpawnZones.Clear();
                m_activeSpawnZones.AddRange(m_allZones);
            }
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
