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
    
    [field: Header("UI")]
    [field: SerializeField] public EventReference uiClick { get; private set; }

    [field: Header("Player SFX")]
    [field: SerializeField] public EventReference playerFootsteps { get; private set; }
    [field: SerializeField] public EventReference playerJump { get; private set; }
    [field: SerializeField] public EventReference playerLand { get; private set; }
    [field: SerializeField] public EventReference playerHit { get; private set; }
    [field: SerializeField] public EventReference shotgunShoot { get; private set; }
    [field: SerializeField] public EventReference shotgunReload { get; private set; }
    [field: SerializeField] public EventReference rocketReload { get; private set; }
    [field: SerializeField] public EventReference rocketShoot { get; private set; }
    [field: SerializeField] public EventReference rocketExplode { get; private set; }
    [field: SerializeField] public EventReference machineGunShoot { get; private set; }
    [field: SerializeField] public EventReference machineGunReload { get; private set; }
    [field: SerializeField] public EventReference riffleShoot { get; private set; }
    [field: SerializeField] public EventReference riffleReload { get; private set; }
    [field: SerializeField] public EventReference meleeSlash { get; private set; }
    [field: SerializeField] public EventReference meleeHit { get; private set; }
    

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
