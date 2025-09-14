using System.Collections;
using System.Collections.Generic;
using FMOD.Studio;
using UnityEngine;

public class EnemyDistance : EnemyBase
{
    [Header("Behaviour Settings")]
    [Tooltip("Time beetween each shot")] [SerializeField] private float m_hitTimer = 5f;
    [Tooltip("Change the radius where the enemy randomly shoot around the player")] [SerializeField] private float m_precisionRadius = 2f;
    [Tooltip("Chance of hitting the player while he is static")] [SerializeField] private int m_staticHitChance = 80;
    [Tooltip("Distance to be safe from the player")] [SerializeField] private float m_fleeDistance = 3f;
    
    [SerializeField] private TriggerDispatcher m_fledBox;
    [SerializeField] private TriggerDispatcher m_shootingBox;
    [SerializeField] private TriggerDispatcher m_detectionBox;
    [SerializeField] private TriggerDispatcher m_looseDetectionBox;
    
    private EventInstance m_enemyAttackSound;
    
    private float m_currentHitTimer = 0f;
    private float m_maxRange = 0;
    protected override void Start()
    {
        base.Start();

        SphereCollider shootingCollider;
        if (m_shootingBox.TryGetComponent<SphereCollider>(out shootingCollider))
        {
            m_maxRange = shootingCollider.radius;
        }
        
        m_fledBox.OnEnter += OnFledBoxEnter;
        m_fledBox.OnExit += OnFledBoxExit;
        
        m_shootingBox.OnEnter += OnShootingBoxEnter;
        m_shootingBox.OnExit += OnShootingBoxExit;

        m_detectionBox.OnEnter += OnDetectionBoxEnter;
        m_looseDetectionBox.OnExit += OnLooseDetectionExit;
        
        m_enemyAttackSound = AudioManager.Instance.CreateEventInstance(FMODEvents.Instance.enemyAttack);
    }
    
    protected void OnDestroy()
    {
        m_fledBox.OnEnter -= OnFledBoxEnter;
        m_fledBox.OnExit -= OnFledBoxExit;
        
        m_shootingBox.OnEnter -= OnShootingBoxEnter;
        m_shootingBox.OnExit -= OnShootingBoxExit;

        m_detectionBox.OnEnter -= OnDetectionBoxEnter;
        
        m_looseDetectionBox.OnExit -= OnLooseDetectionExit;
    }

    protected override void Update()
    {
        base.Update();
        
        if (m_state == State.Idle)
        {
            SetAgentMovingState(false);
        }
        else if (m_state == State.Running)
        {
            SetAgentMovingState(true);
            m_agent.SetDestination(m_player.gameObject.transform.position);
        }
        else if (m_state == State.Dead)
        {
            // TODO : Change behavior with IENUMERATOR on AiManager 
            gameObject.SetActive(false);
        }
        else if (m_state == State.Fled)
        {
            SetAgentMovingState(true);
            Fled();
        }
        else if (m_state == State.Hitting) // Done
        {
            SetAgentMovingState(false);
            
            m_currentHitTimer += Time.deltaTime;
            if (m_state == State.Hitting && m_currentHitTimer >= m_hitTimer)
            {
                if (ShootRayCast())
                {
                    m_player.TakeDamage(m_damage);
                }
                m_currentHitTimer = 0f;
            }
        }

        UpdateAnimation();
        UpdateSound();
    }

    // true : Hit the player | false : Miss the player
    private bool ShootRayCast()
    {
        CharacterController playerController;
        if (m_player.TryGetComponent<CharacterController>(out playerController))
        {
            if (playerController.velocity.magnitude != 0)
            {
                Vector3 hitDestination = m_player.transform.position + Random.onUnitSphere * m_precisionRadius;
                
                RaycastHit hit;
                Ray ray = new Ray(transform.position, (hitDestination - transform.position).normalized);
                Debug.DrawRay(ray.origin, ray.direction * m_maxRange, Color.red, 5.0f);
                
                if (Physics.Raycast(ray, out hit, m_maxRange) && hit.collider.gameObject.CompareTag(m_playerDetectionTag))
                {
                    return true;
                }
            }
            else
            {
                Ray ray = new Ray(transform.position, (m_player.transform.position - transform.position).normalized);
                Debug.DrawRay(ray.origin, ray.direction * (m_player.transform.position - transform.position).magnitude, Color.red, 1.0f);
                
                int random = Random.Range(1, 101);
                if (random <= m_staticHitChance)
                {
                    return true;
                }
            }
        }
        return false;
    }

    private void Fled()
    {
        Vector3 fleeDirection = (transform.position - m_player.transform.position).normalized;
        Vector3 fleeTarget = transform.position + fleeDirection * m_fleeDistance;

        UnityEngine.AI.NavMeshHit hit;
        if (UnityEngine.AI.NavMesh.SamplePosition(fleeTarget, out hit, m_fleeDistance, UnityEngine.AI.NavMesh.AllAreas))
        {
            m_agent.isStopped = false;
            m_agent.SetDestination(hit.position);
        }
    }
    
    private void OnShootingBoxEnter(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_state = State.Hitting;
        }
    }
    
    private void OnShootingBoxExit(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_state = State.Running;
        }
    }

    private void OnDetectionBoxEnter(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_state = State.Running;
        }
    }
    
    private void OnLooseDetectionExit(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_state = State.Idle;
        }
    }

    private void OnFledBoxEnter(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_state = State.Fled;
        }

    }

    private void OnFledBoxExit(Collider other)
    {
        if (other.CompareTag(m_playerDetectionTag))
        {
            m_state = State.Hitting;
        }
    }
    
    private void UpdateSound()
    {
        if (m_state == State.Hitting)
        {

            PLAYBACK_STATE playbackState;
            m_enemyAttackSound.getPlaybackState(out playbackState);

            if (playbackState.Equals(PLAYBACK_STATE.STOPPED))
            {
                m_enemyAttackSound.start();
            }
        }
        else
        {
            m_enemyAttackSound.stop(STOP_MODE.ALLOWFADEOUT);
        }
    }
    private void UpdateAnimation()
    {
        m_animator.SetBool(m_runningParameter, false);
        m_animator.SetBool(m_hittingParameter, false);
        m_animator.SetBool(m_fleeingParameter, false);

        switch (m_state)
        {
            case State.Running:
                m_animator.SetBool(m_runningParameter, true);
                break;
            case State.Hitting:
                m_animator.SetBool(m_hittingParameter, true);
                break;
            case State.Fled:
                m_animator.SetBool(m_fleeingParameter, true);
                break;
            case State.Idle:
            default:
                break;
        }
    }
    
    
}
