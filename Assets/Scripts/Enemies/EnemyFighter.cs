using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public class EnemyFighter : EnemyBase
{
    [SerializeField] private TriggerDispatcher m_hitBox;
    [SerializeField] private TriggerDispatcher m_detectionBox;
    
    protected override void Start() 
    {
        base.Start();
        m_agent.SetDestination(GameObject.FindGameObjectWithTag("Player").transform.position);

        m_hitBox.OnEnter += OnHitBoxEnter;
        
        m_detectionBox.OnEnter += OnDetectionBoxEnter;
    }
    void Update()
    {
        //m_agent.SetDestination(GameObject.FindGameObjectWithTag("Player").transform.position);
        
        
    }

    public void SetTarget(Transform target)
    {
        m_agent.SetDestination(target.position);
    }

    private void OnDetectionBoxEnter(Collider other)
    {
        Debug.Log("Detection Box Enter");
        
    }
    
    private void OnHitBoxEnter(Collider other)
    {
        Debug.Log("Hit Box Enter");
    }
    
}
