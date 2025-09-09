using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager Instance;
    public static GameManager Get => Instance;
    
    public void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    [SerializeField] private float m_XSensitivity = 1.0f;
    [HideInInspector] public float xSensitivity => m_XSensitivity;
    
    [SerializeField] private float m_YSensitivity = 1.0f;
    [HideInInspector] public float ySensitivity => m_YSensitivity;

    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
