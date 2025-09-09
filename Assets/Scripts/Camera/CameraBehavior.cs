using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraBehavior : MonoBehaviour
{
    #region Private members

    [SerializeField] private Transform player;
    [SerializeField] private float smooth;
    [SerializeField] private Vector3 offset;
    [SerializeField] private Vector3 rotation;
    
    private Vector3 velocity = Vector3.zero;
    private float mSmooth;
    private float smoothTimer;
    private float smoothTime = 0.1f;
    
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
        this.transform.rotation = player.rotation * Quaternion.Euler(rotation.x, rotation.y, rotation.z);
    }

    private void SmoothTimer()
    {
        smoothTimer += Time.deltaTime;
        if (smoothTimer >= smoothTime)
            mSmooth = smooth;
    }
}