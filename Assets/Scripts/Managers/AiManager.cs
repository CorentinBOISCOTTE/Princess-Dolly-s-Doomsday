using System.Collections;
using System.Collections.Generic;
using FMOD;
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
    
    [SerializeField] private NavMeshSurface m_surface;
    [SerializeField] private PlayerController m_player;

    [SerializeField] private GameObject m_enemySmallFighterPrefab;
    [SerializeField] private GameObject m_enemyFighterPrefab;
    [SerializeField] private GameObject m_enemyBigFighterPrefab;
    [SerializeField] private GameObject m_enemyDistancePrefab;
    [SerializeField] private GameObject m_enemyBuffDistancePrefab;
    
    [SerializeField] private List<GameObject> m_spawners;
    
    private int m_currentWave = 1;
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
    }

    // Update is called once per frame
    private void Update()
    {
        
    }

    private void SpawnWave()
    {
        
    }
}
