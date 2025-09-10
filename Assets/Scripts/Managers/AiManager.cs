using System.Collections;
using System.Collections.Generic;
using FMOD;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.UI;

public class AiManager : MonoBehaviour
{
    [SerializeField] private NavMeshSurface m_surface;
    [SerializeField] private PlayerController m_player;

    private int m_currentWave = 1;
    private void Awake()
    {
        if (m_surface == null)
        {
            m_surface = FindObjectOfType<NavMeshSurface>();
        }

        if (m_player == null)
        {
            m_player = FindObjectOfType<PlayerController>();
        }
    }
    private void Start()
    {
        
    }

    // Update is called once per frame
    private void Update()
    {
        
    }

    private void SpawnWave()
    {
        
    }
}
