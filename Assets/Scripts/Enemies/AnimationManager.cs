using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    [SerializeField] private EnemyBase m_enemy;
    [SerializeField] private Animator m_animator;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (m_enemy.GetState() == EnemyBase.State.Idle)
        {
            
        }
    }
}
