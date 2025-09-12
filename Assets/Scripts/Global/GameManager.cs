using UnityEngine;
using UnityEngine.Events;

public enum Gamestate
    {
        Menus,
        Playing
    }

    public enum Gamescene
    {
        Mainmenu = 0,
        Level1 = 1
    }

public class GameManager : MonoBehaviour
{
    #region Parameters

    private static GameManager instance;

    private Gamestate m_state;
    private Gamescene m_scene;
    
    [SerializeField] private float m_XSensitivity = 1.0f;
    public float xSensitivity => m_XSensitivity;
    
    [SerializeField] private float m_YSensitivity = 1.0f; 
    public float ySensitivity => m_YSensitivity;
    
    private bool m_isPlaying = false;

    public bool IsPlaying
    {
        get => m_isPlaying;
        set => m_isPlaying = value;
    }

    public void Pause()
    {
        m_state = Gamestate.Menus;
        SwitchTimescale();
        
        m_isPlaying = false;
    }

    public void Resume()
    {
        m_state = Gamestate.Playing;
        SwitchTimescale();
        
        m_isPlaying = true;
    }
    #endregion

    
    #region Getters/Setters
    public static GameManager Instance
    {
        get
        {
            if (!instance)
            {
                Debug.LogError("There is no existing instance of GameManager!");
                instance = FindObjectOfType<GameManager>();
            }
            return instance;
        }
    }
    

    public Gamestate State
    {
        get => m_state;

        set
        {
            if (m_state == value)
                return;
            
            m_state = value;
            onGamestateUpdate.Invoke(m_state);
        }
    }

    public Gamescene Scene
    {
        get => m_scene;

        set
        {
            if (m_scene == value)
                return;
            
            m_scene = value;
            onGamesceneUpdate.Invoke(m_scene);
        }
    }
    #endregion

    #region Event List
    [HideInInspector] public UnityEvent<Gamestate> onGamestateUpdate;
    [HideInInspector] public UnityEvent<Gamescene> onGamesceneUpdate;
    #endregion

    #region Unity Methods
    private void Awake()
    {
        if (instance && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        Cursor.lockState = CursorLockMode.Confined;
    }

    private void OnDestroy()
    {
        /*if (data != null)
            data.onPlayerDeath.RemoveListener(HandlePlayerDeath);*/
    }
    #endregion

    #region Custom Methods
    public void HandlePlayerDeath()
    {
        State = Gamestate.Menus;
        UIManager.Instance.SwitchPanel(UIState.Lose);
        SwitchTimescale();
    }

    public void SwitchTimescale()
    {
        if (m_state.Equals(Gamestate.Menus) && Time.timeScale != 0f)
            Time.timeScale = 0f;
        else if (m_state.Equals(Gamestate.Playing) && Time.timeScale != 1f)
            Time.timeScale = 1f;
    }
    #endregion
}