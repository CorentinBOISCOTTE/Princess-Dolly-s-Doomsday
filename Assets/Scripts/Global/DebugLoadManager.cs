using Global;
using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
[DefaultExecutionOrder(-5)]
public class DebugLoadManager : MonoBehaviour
{
    #region Script Parameters
    public Gamescene scene;
    public bool instantiatePrefab = false;
    public GameObject prefabManager;
    #endregion

    #region Fields
    #endregion

    #region Properties
    #endregion

    #region Unity Methods
    void Awake()
    {
        if (instantiatePrefab)
            InstantiateManager();
        else
            LoadScene();
    }
    #endregion

    #region Methods
    #endregion

    #region Implementation
    private void LoadScene()
    {
        if (GameManager.Instance == null)
            SceneManager.LoadScene((int)scene);
    }

    private void InstantiateManager()
    {
        if (prefabManager == null)
        {
            Debug.LogError("No manager prefab set");
            return;
        }

        if (GameManager.Instance == null)
            Instantiate(prefabManager);

        UIManager.Instance.SwitchPanel(UIState.HUD);
        GameManager.Instance.State = Gamestate.Playing;

        Destroy(gameObject);
    }
    #endregion
}

#endif