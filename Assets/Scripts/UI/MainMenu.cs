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
        GameManager.Instance.
        AudioManager.instance.PlaySingleTime(FMODEvents.instance.uiClick, transform.position);
        //AudioManager.instance.PlayInList(AudioManager.Instance.soundList[0], "click", false);
        SceneManager.LoadSceneAsync(2);
        GameManager.Instance.IsPlaying = true;
        Debug.Log("Click");
        
        UIManager.Instance.SwitchPanel(UIState.HUD);
    }

    /*public void SettingsButton()
    {
        UIManager.Instance.SwitchPanel(UIState.SETTINGS);
        AudioManager.Instance.PlayInList(AudioManager.Instance.soundList[0], "click", false);
        AudioManager.Instance.PlayInList(AudioManager.Instance.soundList[0], "ui_bookpage_01", false);
    }

    public void ControlsButton()
    {
        UIManager.Instance.SwitchPanel(UIState.CONTROLS);
        AudioManager.Instance.PlayInList(AudioManager.Instance.soundList[0], "click", false);
        AudioManager.Instance.PlayInList(AudioManager.Instance.soundList[0], "ui_bookpage_01", false);
    }*/

    public void QuitButton()
    {
        //AudioManager.Instance.PlayInList(AudioManager.Instance.soundList[0], "click", false);
        AudioManager.instance.PlaySingleTime(FMODEvents.instance.uiClick, transform.position);
        Application.Quit();
    }
    #endregion
}