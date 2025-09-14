using System.Collections.Generic;
using UnityEngine;

public class Rocket : MonoBehaviour
{
    [SerializeField] private float m_speed;
    [SerializeField] private float m_radius;
    [SerializeField] private float m_lifeTime;
    [SerializeField] private Rigidbody m_rigidBody;
    [SerializeField] private float m_ejectingForce;
    
    private int m_damage;

    private float m_timeAlive = 0f;
    
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        m_rigidBody.MovePosition((transform.forward * m_speed * Time.deltaTime) + transform.position);
        
        m_timeAlive += Time.deltaTime;
        
        if (m_timeAlive >= m_lifeTime)
        {
            Explode();
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.CompareTag("Player"))
            return;
        
        AudioManager.Instance.PlaySingleTime(FMODEvents.Instance.rocketExplode, transform.position);
        Explode();
        Destroy(this.gameObject);
    }

    private void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, m_radius);
        HashSet<GameObject> processed = new HashSet<GameObject>();

        foreach (Collider collider in colliders)
        {
            GameObject root = collider.transform.root.gameObject;

            if (!processed.Add(root))
                return;
            
            if (root.CompareTag("Player"))
            {
                PlayerController playerController = root.GetComponent<PlayerController>();
                Vector3 direction = (playerController.gameObject.transform.position - transform.position).normalized;
                Vector3 force = new Vector3(direction.x * m_ejectingForce * 0.25f, direction.y * m_ejectingForce, direction.z * m_ejectingForce * 0.25f);
                playerController.AddVelocity(force);
                Debug.Log(force);
            }
            else if (root.CompareTag("Enemy"))
            {
                root.GetComponent<EnemyBase>().ReceiveDamages(m_damage);
            }
        }
    }

    public void SetDamage(int damage)
    {
        m_damage = damage;
    }
}
