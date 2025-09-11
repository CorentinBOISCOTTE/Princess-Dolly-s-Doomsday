using FMODUnity;
using UnityEngine;


public class FMODEvents : MonoBehaviour
{
    public static FMODEvents instance { get; private set; }
    
    
    [field: Header("Musics")]
    [field: SerializeField] public EventReference musicMenu { get; private set; }
    [field: SerializeField] public EventReference musicGame { get; private set; }
    

    [field: Header("Ambient Sounds")]
    [field: SerializeField] public EventReference ambMenu { get; private set; }
    [field: SerializeField] public EventReference ambGame { get; private set; }
    
    

    [field: Header("Player SFX")]
    [field: SerializeField] public EventReference playerFootsteps { get; private set; }
    

    [field: Header("Enemy SFX")]
    [field: SerializeField] public EventReference enemyAttack { get; private set; }
    //[field: SerializeField] public EventReference ambGame { get; private set; }
    
    private void Awake()
    {
        if (instance)
            Debug.LogError("Found more than one FMOD Events instance in the scene.");
        
        instance = this;
    }
}
