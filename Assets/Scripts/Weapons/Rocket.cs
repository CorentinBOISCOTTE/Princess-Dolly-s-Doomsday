using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rocket : MonoBehaviour
{
    [SerializeField] private float m_speed;
    [SerializeField] private float m_radius;
    [SerializeField] private int m_damage;
    [SerializeField] private float m_lifeTime;
    [SerializeField] private Rigidbody m_rigidBody;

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
            Explode();
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.CompareTag("Player"))
            return;
        
        Explode();
    }

    private void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, m_radius);

        foreach (Collider collider in colliders)
        {
            GameObject root = collider.transform.root.gameObject; // Player root
            Debug.Log("Hit root: " + root.name);
        }
        
        Destroy(this.gameObject);
    }
}
