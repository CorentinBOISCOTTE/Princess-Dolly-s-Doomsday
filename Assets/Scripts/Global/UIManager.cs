using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public enum UIState
{
    None = -1,
    MainMenu = 0,
    HUD,
    Pause,
    Lose
}

public class UIManager : MonoBehaviour
{
    #region Parameters
    public GameObject background;

    private static UIManager instance;
    [HideInInspector] public Camera cam;
    private UIState state;

    /*
     * All UI GameObjects
     */
    public List<GamePanel> panelList;
    #endregion

    #region Getters/Setters
    public static UIManager Instance
    {
        get
        {
            if (instance == null)
                Debug.LogError("There is no existing instance of UIManager!");

            return instance;
        }
    }

    public UIState State
    {
        get
        {
            return state;
        }

        set
        {
            if (state != value)
            {
                state = value;
                onUIStateUpdate.Invoke(state);
            }
        }
    }
    #endregion

    #region Event List
    [HideInInspector] public UnityEvent<UIState> onUIStateUpdate;
    #endregion

    #region Unity Callbacks
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(this);
            return;
        }

        instance = this;
        cam = Camera.main;
    }
    #endregion

    #region Custom Methods
    public void SwitchPanel(UIState state)
    {
        foreach (var panel in panelList)
        {
            if (panel.State == state)
                panel.Enable();
            else
                panel.Disable();
        }
    }
    #endregion
}