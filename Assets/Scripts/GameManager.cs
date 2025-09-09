using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager m_instance;
    public static GameManager Get => m_instance;
    
    public void Awake()
    {
        if (m_instance != null)
        {
            Destroy(this);
            return;
        }
        m_instance = this;
    }

    [SerializeField] private float m_XSensitivity = 1.0f;
    [HideInInspector] public float xSensitivity => m_XSensitivity;
    
    [SerializeField] private float m_YSensitivity = 1.0f;
    [HideInInspector] public float ySensitivity => m_YSensitivity;

    private bool m_isPlaying = false;
    [HideInInspector] public bool isPlaying => m_isPlaying;

    public void Pause()
    {
        m_isPlaying = false;
    }

    public void Resume()
    {
        m_isPlaying = true;
    }
}
