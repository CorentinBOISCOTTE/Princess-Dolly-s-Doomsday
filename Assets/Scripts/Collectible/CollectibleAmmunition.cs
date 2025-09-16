using UnityEngine;

public class CollectibleAmmunition : CollectibleBase
{
    [SerializeField] private int m_pourcentageMaxAmmunition = 50;
    protected override void GiveToPLayer(GameObject player)
    {
        player.GetComponent<PlayerCharacter>().AddAmmunitions(m_pourcentageMaxAmmunition);
    }
}
