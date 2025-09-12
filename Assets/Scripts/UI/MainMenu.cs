using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenu : GamePanel
{
    #region Parameters
    #endregion

    #region Unity Callbacks
    private void Awake()
    {
        State = UIState.MainMenu; // Update UIState for the UIManager to detect changes
    }

    private void Update()
    {
    }
    #endregion

    #region Custom Methods
    public override void Enable()
    {
        GameManager.Instance.State = Gamestate.Menus;
        SceneManager.LoadSceneAsync(1);

        gameObject.SetActive(true);
        UIManager.Instance.background.SetActive(true);

        EventSystem.current.SetSelectedGameObject(firstButton);
    }

    public override void Disable()
    {
        gameObject.SetActive(false);
        UIManager.Instance.background.SetActive(false);
    }

    public void PlayButton()
    {
        GameManager.Instance.State = Gamestate.Playing;
        GameManager.Instance.IsPlaying = true;
        AudioManager.instance.PlaySingleTime(FMODEvents.instance.uiClick, transform.position);
        
        SceneManager.LoadSceneAsync(2);
        GameManager.Instance.IsPlaying = true;
        Debug.Log("Click");
        
        UIManager.Instance.SwitchPanel(UIState.HUD);
    }
    

    public void QuitButton()
    {
        AudioManager.instance.PlaySingleTime(FMODEvents.instance.uiClick, transform.position);
        Application.Quit();
    }
    #endregion
}