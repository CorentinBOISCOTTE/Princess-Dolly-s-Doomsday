using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectibleBase : MonoBehaviour
{
    protected virtual void OnTriggerEnter(Collider collider)
    {
        GameObject colliderGameObject = collider.gameObject;
        
        if (colliderGameObject.CompareTag("Player"))
            GiveToPLayer(colliderGameObject);
        
        Destroy(gameObject);
    }

    protected virtual void GiveToPLayer(GameObject player)
    {
        
    }
}
