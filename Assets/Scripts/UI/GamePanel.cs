using UnityEngine;

public class GamePanel : MonoBehaviour
{
    #region Parameters
    public UIState State;
    public GameObject firstButton;
    #endregion

    #region Getters/Setters
    #endregion

    #region Unity Callbacks
    #endregion

    #region Custom Methods
    public virtual void Enable()
    {  
    }

    public virtual void Disable()
    {
    }
    #endregion
}