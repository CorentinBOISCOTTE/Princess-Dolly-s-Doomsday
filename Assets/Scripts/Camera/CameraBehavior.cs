using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class CameraBehavior : MonoBehaviour
{
    #region Private members

    [SerializeField] private Transform player;
    [SerializeField] private float smooth;
    [SerializeField] private Vector3 offset;
    [SerializeField] private Vector3 rotation;
    [SerializeField] private InputActionReference rotateAction;
    
    private Vector3 velocity = Vector3.zero;
    private float mSmooth;
    private float smoothTimer;
    private float smoothTime = 0.1f;
    private float xRotation = 0f;
    private float look;
    
    private GameManager mGameManager;

    private GameManager gameManager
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
        this.transform.position = player.position + offset;
        mSmooth = 0f;
        smoothTimer = 0f;
    }
    
    void Update()
    {
        SmoothTimer();
        Vector3 target = player.position + offset;
        Vector3 dir = Vector3.SmoothDamp(this.transform.position, target, ref velocity, mSmooth);
        this.transform.position = dir;
        Rotate();
    }

    private void OnEnable()
    {
        rotateAction.action.Enable();
        
        rotateAction.action.performed += OnRotate;
        rotateAction.action.canceled += OnRotate;
    }

    private void OnDisable()
    {
        rotateAction.action.Disable();
        
        rotateAction.action.performed -= OnRotate;
        rotateAction.action.canceled -= OnRotate;
    }

    private void SmoothTimer()
    {
        smoothTimer += Time.deltaTime;
        if (smoothTimer >= smoothTime)
            mSmooth = smooth;
    }

    private void Rotate()
    {
        xRotation -= look * gameManager.xSensitivity * Time.deltaTime;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.rotation = Quaternion.Euler(xRotation, player.eulerAngles.y, 0f);
    }

    private void OnRotate(InputAction.CallbackContext context)
    {
        look = context.ReadValue<float>();
    }
}