using System.Collections.Generic;
using UnityEngine;

public class Rocket : MonoBehaviour
{
    [SerializeField] private float m_speed = 100.0f;
    [SerializeField] private float m_radius = 10.0f;
    [SerializeField] private float m_lifeTime = 5.0f;
    [SerializeField] private Rigidbody m_rigidBody = null;
    [SerializeField] private float m_ejectingForce = 20.0f;
    
    private int m_damage;

    private float m_timeAlive = 0f;
    
    
    private void Update()
    {
        m_timeAlive += Time.deltaTime;

        if (!(m_timeAlive >= m_lifeTime))
            return;
        
        Explode();
        Destroy(gameObject);
    }


    private void FixedUpdate()
    {
        m_rigidBody.MovePosition(transform.forward * (m_speed * Time.fixedDeltaTime) + transform.position);
    }


    private void OnTriggerEnter(Collider playerCollider)
    {
        if (playerCollider.gameObject.CompareTag("Player"))
            return;
        
        AudioManager.Instance.PlaySingleTime(FMODEvents.Instance.rocketExplode, transform.position);
        Explode();
        Destroy(gameObject);
    }

    private void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, m_radius);
        HashSet<GameObject> processed = new();

        foreach (Collider objCollider in colliders)
        {
            GameObject root = objCollider.transform.root.gameObject;

            if (!processed.Add(root))
                return;
            
            if (root.CompareTag("Player"))
            {
                root.TryGetComponent(out PlayerController playerController);
                Vector3 direction = (playerController.gameObject.transform.position - transform.position).normalized;
                Vector3 force = new(direction.x * m_ejectingForce * 0.25f, direction.y * m_ejectingForce, direction.z * m_ejectingForce * 0.25f);
                playerController.AddVelocity(force);
                Debug.Log(force);
            }
            else if (root.CompareTag("Enemy"))
            {
                root.TryGetComponent(out EnemyBase enemyBase);
                enemyBase.ReceiveDamages(m_damage);
            }
        }
    }

    public void SetDamage(int damage)
    {
        m_damage = damage;
    }
}
