using System.ComponentModel;
using UnityEngine;

public class UIPanel : MonoBehaviour
{
    #region Parameters

    [ReadOnly(true)] public UIState State;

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