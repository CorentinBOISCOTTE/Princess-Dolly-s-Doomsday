using UnityEngine;


public class WeaponBase : MonoBehaviour
{
    [SerializeField] private float m_fireRate = 0.1f;
    [SerializeField] private float m_reloadTime = 0.1f;
    [SerializeField] private float m_bulletDamage = 10.0f;
    [SerializeField] private int m_magazineSize = 5;


    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            OnFire();
        }
    }


    public void OnFire()
    {
        RaycastHit hit = new();
        Ray ray = Camera.main!.ScreenPointToRay(Input.mousePosition);
        Debug.DrawRay(ray.origin, ray.direction * 100.0f, Color.red, 5.0f);
        Debug.Log("Boom");
    }

    
    public void OnReload()
    {
        
    }


    public void OnHit()
    {
        
    }
}
