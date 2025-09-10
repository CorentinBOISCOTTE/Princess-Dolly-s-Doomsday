using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerDispatcher : MonoBehaviour
{
    public delegate void TriggerDelegate(Collider other);
    public event TriggerDelegate OnEnter;
    public event TriggerDelegate OnStay;
    public event TriggerDelegate OnExit;

    private void OnTriggerEnter(Collider other)
    {
        OnEnter?.Invoke(other);
    }

    private void OnTriggerExit(Collider other)
    {
        OnExit?.Invoke(other);
    }
    
    private void OnTriggerStay(Collider other)
    {
        OnStay?.Invoke(other);
    }
}
