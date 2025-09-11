using FMODUnity;
using UnityEngine;


public class FMODEvents : MonoBehaviour
{
    [field: Header("Ambience")]
    [field: SerializeField] public EventReference ambience { get; private set; }

    [field: Header("Music")]
    [field: SerializeField] public EventReference music { get; private set; }

    [field: Header("Player SFX")]
    [field: SerializeField] public EventReference playerFootsteps { get; private set; }

    public static FMODEvents instance { get; private set; }

    
    private void Awake()
    {
        if (instance)
            Debug.LogError("Found more than one FMOD Events instance in the scene.");
        
        instance = this;
    }
}
