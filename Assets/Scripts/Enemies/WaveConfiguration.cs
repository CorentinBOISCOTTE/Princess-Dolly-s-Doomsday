using System.Collections.Generic;
using UnityEngine;


/* Parameters
 * Base low-wave number of enemies:
 * Base medium-wave number of enemies:
 * Base hard-wave number of enemies:
 * Percentage of difficulty increment (number of enemies)
 */


[CreateAssetMenu(menuName = "AI/Wave Configuration", fileName = "WaveConfiguration")]
public class WaveConfiguration : ScriptableObject
{
    [System.Serializable]
    public class EnemyWeight
    {
        public GameObject prefab;
        [Range(0, 100)] public int weight;
    }
    
    [System.Serializable]
    public class EnemyWavePool
    {
        public string name;
        public List<EnemyWeight> enemies;
    }
    
    public enum WaveIntensity
    {
        Low = 0,
        Medium = 1,
        Hard = 2
    }
    
    [Header("Wave Settings")]
    public List<WaveIntensity> waveIntensityOrder = new();
    public List<EnemyWavePool> enemyPoolsBeforeThirdLevel = new();
    public List<EnemyWavePool> enemyPoolsAfterThirdLevel = new();

    [Header("Level Thresholds")]
    public int secondLevel = 15;
    public int thirdLevel = 30;

    [Header("Enemies & Wave Timing")]
    public int enemiesPerZone = 10;
    [Tooltip("In seconds")] public float timeBetweenWaves = 2.5f;
}
