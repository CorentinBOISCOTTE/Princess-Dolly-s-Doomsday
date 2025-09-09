using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class CameraBehavior : MonoBehaviour
{
    #region Private members

    [SerializeField] private Transform m_player;
    [SerializeField] private float m_smoothValue;
    [SerializeField] private Vector3 m_offset;
    [SerializeField] private Vector3 m_rotation;
    [SerializeField] private InputActionReference m_rotateAction;
    
    private Vector3 m_velocity = Vector3.zero;
    private float m_smooth;
    private float m_smoothTimer;
    private float m_smoothTime = 0.1f;
    private float m_xRotation = 0f;
    private float m_look;
    
    private GameManager mGameManager;

    private GameManager m_gameManager
    {
        get
        {
            if (mGameManager == null)
                mGameManager = GameManager.Get;
            return mGameManager;
        }
    }

    #endregion

    private void Awake()
    {
        this.transform.position = m_player.position + m_offset;
        m_smooth = 0f;
        m_smoothTimer = 0f;
    }
    
    void Update()
    {
        if (!m_gameManager.isPlaying)
            return;
        
        SmoothTimer();
        Vector3 target = m_player.position + m_offset;
        Vector3 dir = Vector3.SmoothDamp(this.transform.position, target, ref m_velocity, m_smooth);
        this.transform.position = dir;
        Rotate();
    }

    private void OnEnable()
    {
        m_rotateAction.action.Enable();
        
        m_rotateAction.action.performed += OnRotate;
        m_rotateAction.action.canceled += OnRotate;
    }

    private void OnDisable()
    {
        m_rotateAction.action.Disable();
        
        m_rotateAction.action.performed -= OnRotate;
        m_rotateAction.action.canceled -= OnRotate;
    }

    private void SmoothTimer()
    {
        m_smoothTimer += Time.deltaTime;
        if (m_smoothTimer >= m_smoothTime)
            m_smooth = m_smoothValue;
    }

    private void Rotate()
    {
        m_xRotation -= m_look * m_gameManager.xSensitivity * Time.deltaTime;
        m_xRotation = Mathf.Clamp(m_xRotation, -80f, 80f);
        transform.localRotation = Quaternion.Euler(m_xRotation, 0f, 0f);
        transform.rotation = Quaternion.Euler(m_xRotation, m_player.eulerAngles.y, 0f);
    }

    private void OnRotate(InputAction.CallbackContext context)
    {
        m_look = context.ReadValue<float>();
    }
}