using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectibleBase : MonoBehaviour
{
    protected virtual void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.CompareTag("Player"))
            GiveToPLayer();
    }

    protected virtual void GiveToPLayer()
    {
        
    }
}
