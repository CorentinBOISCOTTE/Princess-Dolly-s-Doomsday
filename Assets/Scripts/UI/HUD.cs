public class HUD : GamePanel
{
    #region Parameters
    #endregion

    #region Unity Callbacks
    private void Awake()
    {
        State = UIState.HUD; // Update UIState for the UIManager to detect changes
    }

    public override void Enable()
    {
        GameManager.Instance.State = Gamestate.Playing;

        gameObject.SetActive(true);
        UIManager.Instance.background.SetActive(false);
    }

    public override void Disable()
    {
        gameObject.SetActive(false);
    }
    #endregion
}