using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDistance : EnemyBase
{
    [Header("Behaviour Settings")]
    [SerializeField] private float m_hitTimer = 5f;
    [SerializeField] private float m_precisionRadius = 2f;
    
    [SerializeField] private TriggerDispatcher m_fledBox;
    [SerializeField] private TriggerDispatcher m_shootingBox;
    [SerializeField] private TriggerDispatcher m_detectionBox;
    [SerializeField] private TriggerDispatcher m_looseDetectionBox;

    private float m_currentHitTimer = 0f;
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
        
        if (m_state == State.Idle)
        {
            m_agent.isStopped = true;
        }
        else if (m_state == State.Running)
        {
            // Change later
            m_agent.SetDestination(m_player.gameObject.transform.position);
        }
        else if (m_state == State.Dead)
        {
            // TODO : Change behavior 
            gameObject.SetActive(false);
        }
        else if (m_state == State.Hitting)
        {
            m_currentHitTimer += Time.deltaTime;
            if (m_state == State.Hitting && m_currentHitTimer >= m_hitTimer)
            {
                if (ShootRayCast(m_player.transform))
                {
                    m_player.TakeDamage(m_damage);
                    m_currentHitTimer = 0f;
                }
            }
        }
    }

    private bool ShootRayCast(Transform target)
    {
        RaycastHit hit;
        
        //Ray ray = Camera.main!.ScreenPointToRay(Input.mousePosition);
        //Debug.DrawRay(ray.origin, ray.direction * maxWeaponRange, Color.red, 5.0f);
        //
        //if (Physics.Raycast(ray, out RaycastHit hit, maxWeaponRange))
        //    HandleHit(hit, defaultDamage);
        
        
        return false;
    }
    
    private void OnShootingBoxOnter(Collider other)
    {
        PlayerCharacter player;
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_state = State.Hitting;
        }
    }
    
    private void OnShootingBoxExit(Collider other)
    {
        PlayerCharacter player;
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_state = State.Running;
        }
    }
}
