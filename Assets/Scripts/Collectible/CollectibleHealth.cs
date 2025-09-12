using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectibleHealth : CollectibleBase
{
    [SerializeField] private int m_givenHealth = 10;
    protected override void GiveToPLayer(GameObject player)
    {
        player.GetComponent<PlayerCharacter>().AddHealth(m_givenHealth);
    }
}
