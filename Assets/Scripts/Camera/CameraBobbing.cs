using UnityEngine;

public class CameraHolder : MonoBehaviour
{
    [Header("Player Following Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 offset;
    [SerializeField] private float smoothTime = 0.1f;
    
    private Vector3 m_velocity = Vector3.zero;
    
    [Header("Idle Bobbing Settings")]
    [SerializeField] private float m_idleAmplitude = 0.075f;
    [SerializeField] private float m_idleFrequency = 15.0f;
    
    [Header("Movement Bobbing Settings")]
    [SerializeField] private float m_moveAmplitude = 0.075f;
    [SerializeField] private float m_moveFrequency = 15.0f;
    
    [Header("Other Settings")]
    [SerializeField] private float m_bobbingThreshold = 0.1f;
    [SerializeField] private float m_smoothBlending = 5f;
    
    [SerializeField] private CharacterController m_characterController;
    
    private Vector3 m_startPosition = Vector3.zero;
    private float m_bobWeight = 0.0f;
    
    
    private void Start()
    {
        m_startPosition = transform.localPosition;
    }
    

    private void LateUpdate()
    {
        if (!player)
            return;
        
        Vector3 targetPosition = player.position + offset;
        //transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref m_velocity, smoothTime);

        float speed = m_characterController ? m_characterController.velocity.magnitude : 0.0f;
        float targetWeight = speed > m_bobbingThreshold ? 1f : 0f;
        m_bobWeight = Mathf.Lerp(m_bobWeight, targetWeight, Time.deltaTime * m_smoothBlending);
        
        float idleX = Mathf.Sin(Time.time * m_idleFrequency) * m_idleAmplitude;
        float moveX = Mathf.Sin(Time.time * m_moveFrequency) * m_moveAmplitude;
        float bobX = Mathf.Lerp(idleX, moveX, m_bobWeight);

        float idleY = Mathf.Cos(Time.time * m_idleFrequency * 2f) * m_idleAmplitude * 0.5f;
        float moveY = Mathf.Cos(Time.time * m_moveFrequency * 2f) * m_moveAmplitude * 0.5f;
        float bobY = Mathf.Lerp(idleY, moveY, m_bobWeight);
        
        transform.localPosition = m_startPosition + new Vector3(bobX, bobY, 0f);
    }
}
