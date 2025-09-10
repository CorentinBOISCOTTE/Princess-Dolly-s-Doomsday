using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectibleWeapon : CollectibleBase
{
    [SerializeField] private GameObject m_weaponToGive;
    
    protected override void GiveToPLayer(GameObject player)
    {
        player.GetComponent<PlayerCharacter>().AddWeapon(m_weaponToGive);
    }
}
