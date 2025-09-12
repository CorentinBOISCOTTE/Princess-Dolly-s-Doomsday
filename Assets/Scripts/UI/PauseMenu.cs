using UnityEngine.EventSystems;

public class PauseMenu : GamePanel
{
    #region Parameters
    #endregion

    #region Unity Callbacks
    private void Awake()
    {
        State = UIState.Pause; // Update UIState for the UIManager to detect changes
    }
    #endregion

    #region Custom Methods
    public override void Enable()
    {
        GameManager.Instance.State = Gamestate.Menus;

        gameObject.SetActive(true);
        UIManager.Instance.background.SetActive(false);

        EventSystem.current.SetSelectedGameObject(firstButton);
        //Camera.main.GetComponent<Volume>().enabled = true;
    }

    public override void Disable()
    {
        gameObject.SetActive(false);
        //Camera.main.GetComponent<Volume>().enabled = false;
    }

    public void ResumeButton()
    {
        UIManager.Instance.SwitchPanel(UIState.HUD);
        AudioManager.instance.PlaySingleTime(FMODEvents.instance.uiClick, transform.position);
        GameManager.Instance.State = Gamestate.Playing;
        GameManager.Instance.SwitchTimescale();
    }

    public void MainMenuButton()
    {
        AudioManager.instance.PlaySingleTime(FMODEvents.instance.uiClick, transform.position);
        UIManager.Instance.SwitchPanel(UIState.MainMenu);
        GameManager.Instance.State = Gamestate.Menus;
    }
    #endregion
}