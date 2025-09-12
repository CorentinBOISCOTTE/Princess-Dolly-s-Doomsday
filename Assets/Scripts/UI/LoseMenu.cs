using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class LoseMenu : GamePanel
{
    #region Parameters
    #endregion

    #region Unity Callbacks
    private void Awake()
    {
        State = UIState.Lose; // Update UIState for the UIManager to detect changes
    }

    private void Update()
    {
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

    public void RetryButton()
    {
        UIManager.Instance.SwitchPanel(UIState.HUD);

        GameManager.Instance.State = Gamestate.Playing;
        AudioManager.instance.PlaySingleTime(FMODEvents.instance.uiClick, transform.position);

        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenuButton()
    {
        AudioManager.instance.PlaySingleTime(FMODEvents.instance.uiClick, transform.position);
        UIManager.Instance.SwitchPanel(UIState.MainMenu);
        GameManager.Instance.State = Gamestate.Menus;
    }
    #endregion
}