using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AiManager : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private WaveConfiguration waveConfig;
    [SerializeField] private ZoneGroup zoneGroup;
    [SerializeField] private PlayerController player;

    private readonly List<Zone> m_activeSpawnZones = new();
    private Zone m_currentPlayerZone;
    private bool m_canLaunchNewWave = true;
    private bool m_isSpawning = false;
    private int m_currentWave;
    private int m_finishedZones;

    private void Start()
    {
        if (!player)
            player = FindFirstObjectByType<PlayerController>();
        
        if (zoneGroup.spawnableZones.Count == 0)
            Debug.LogWarning("[AiManager] No spawnable zones set in ZoneGroup.");

        m_currentPlayerZone = zoneGroup.nonSpawnableZones.FirstOrDefault();
        
        int enumCount = System.Enum.GetValues(typeof(WaveConfiguration.WaveIntensity)).Length;
        if (waveConfig.enemyPoolsBeforeThirdLevel.Count != enumCount)
        {
            Debug.LogWarning($"[AiManager] enemyPoolsBeforeThirdLevel has {waveConfig.enemyPoolsBeforeThirdLevel.Count} entries " +
                             $"but WaveIntensity enum has {enumCount} values. Please fix in WaveConfiguration.");
        }

        if (waveConfig.enemyPoolsAfterThirdLevel.Count != enumCount)
        {
            Debug.LogWarning($"[AiManager] enemyPoolsAfterThirdLevel has {waveConfig.enemyPoolsAfterThirdLevel.Count} entries " +
                             $"but WaveIntensity enum has {enumCount} values. Please fix in WaveConfiguration.");
        }
    }

    private void Update()
    {
        if (!m_canLaunchNewWave)
        {
            CheckZonesFinished();
            return;
        }
        
        if (zoneGroup.nonSpawnableZones.Contains(m_currentPlayerZone))
            return;

        LaunchWave();
        m_canLaunchNewWave = false;
        m_finishedZones = 0;
    }

    private void LaunchWave()
    {
        if (m_isSpawning)
            return;
        
        m_isSpawning = true;
        
        ++m_currentWave;
        WaveConfiguration.WaveIntensity intensity = GetCurrentIntensity();
        Dictionary<GameObject, int> pool = GetCurrentEnemyPool(intensity);

        SetActiveSpawnZones();

        foreach (Zone zone in m_activeSpawnZones)
            zone.SpawnWave(pool, waveConfig.enemiesPerZone);
    }

    private WaveConfiguration.WaveIntensity GetCurrentIntensity()
    {
        List<WaveConfiguration.WaveIntensity> list = waveConfig.waveIntensityOrder;
        return list[(m_currentWave - 1) % list.Count];
    }

    private Dictionary<GameObject, int> GetCurrentEnemyPool(WaveConfiguration.WaveIntensity intensity)
    {
        List<WaveConfiguration.EnemyWavePool> list = m_currentWave > waveConfig.thirdLevel
            ? waveConfig.enemyPoolsAfterThirdLevel
            : waveConfig.enemyPoolsBeforeThirdLevel;

        int index = (int)intensity;
        
        if (index < 0 || index >= list.Count)
        {
            Debug.LogError(
                $"[AiManager] WaveIntensity '{intensity}' (index {index}) is out of range for the selected pool list (size {list.Count}). " +
                $"Ensure your WaveConfiguration lists have one entry per WaveIntensity value."
            );
            
            return new Dictionary<GameObject, int>();
        }

        WaveConfiguration.EnemyWavePool selectedPool = list[index];
        return selectedPool.enemies.ToDictionary(e => e.prefab, e => e.weight);
    }

    private void SetActiveSpawnZones()
    {
        m_activeSpawnZones.Clear();

        if (m_currentWave <= waveConfig.secondLevel)
        {
            if (m_currentPlayerZone) 
                m_activeSpawnZones.Add(m_currentPlayerZone);
            else
                Debug.LogError("[AiManager] The player currently sits in an undefined zone, so the wave cannot spawn here!" + 
                               "Ensure the players starts in a valid zone and that ZoneGroup.nonSpawnableZones contains at least one element.");
        }
        else if (m_currentWave <= waveConfig.thirdLevel)
        {
            m_activeSpawnZones.Add(m_currentPlayerZone);
            List<Zone> otherZones = zoneGroup.spawnableZones.Where(z => z != m_currentPlayerZone).ToList();

            if (otherZones.Count > 0)
                m_activeSpawnZones.Add(otherZones[Random.Range(0, otherZones.Count)]);
        }
        else
        {
            m_activeSpawnZones.AddRange(zoneGroup.spawnableZones);
        }
    }

    
    private void CheckZonesFinished()
    {
        m_finishedZones = m_activeSpawnZones.Count(z => z.HasFinishedSpawning && z.AreAllEnemiesDead);

        if (m_finishedZones == m_activeSpawnZones.Count)
            StartCoroutine(LaunchNextWaveRoutine());
    }

    
    private IEnumerator LaunchNextWaveRoutine()
    {
        yield return new WaitForSeconds(waveConfig.timeBetweenWaves);
        m_canLaunchNewWave = true;
        m_isSpawning = false;
    }

    
    #region Zone Triggers
    public void SetCurrentZone(Zone zone)
    {
        m_currentPlayerZone = zone;
    }
    #endregion
}
