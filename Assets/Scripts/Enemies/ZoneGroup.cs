using System.Collections.Generic;
using UnityEngine;

public class ZoneGroup : MonoBehaviour
{
    [Header("Spawn Zones")]
    public List<Zone> spawnableZones = new();

    [Header("Non-spawnable Zones")]
    public List<Zone> nonSpawnableZones = new();
}
