using UnityEngine;

public class CollisionDispatcher : MonoBehaviour
{
    public delegate void CollisionDelegate(Collision other);
    public event CollisionDelegate OnEnter;
    public event CollisionDelegate OnStay;
    public event CollisionDelegate OnExit;

    private void OnCollisionEnter(Collision other)
    {
        OnEnter?.Invoke(other);
    }

    private void OnCollisionExit(Collision other)
    {
        OnExit?.Invoke(other);
    }
    
    private void OnCollisionStay(Collision other)
    {
        OnStay?.Invoke(other);
    }
}
