using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesManager : MonoBehaviour
{
    #region Parameters
    #endregion

    #region Getters/Setters
    #endregion

    #region Unity Callbacks
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    #endregion

    #region Custom Methods
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AudioManager.Instance.Cleanup();
        UIManager.Instance.cam = Camera.main;
        SwitchScene(scene);
        PlaySceneMusic();

        if (scene.buildIndex == 1)
            GameManager.Instance.State = Gamestate.Menus;
        else if (scene.buildIndex == 2)
            GameManager.Instance.State = Gamestate.Playing;
        
        GameManager.Instance.SwitchTimescale();
    }

    private void PlaySceneMusic()
    {
        switch (GameManager.Instance.Scene)
        {
            case Gamescene.Mainmenu:
                AudioManager.Instance.InitAmbient(FMODEvents.Instance.ambMenu);
                AudioManager.Instance.InitMusic(FMODEvents.Instance.musicMenu);
                break;

            case Gamescene.Level1:
                AudioManager.Instance.InitAmbient(FMODEvents.Instance.ambGame);
                AudioManager.Instance.InitMusic(FMODEvents.Instance.musicGame);
                break;
        }
    }

    private void SwitchScene(Scene scene)
    {
        switch (scene.buildIndex)
        {
            case 0:
            
            case 1:
                GameManager.Instance.Scene = Gamescene.Mainmenu;
                break;

            case 2:
                GameManager.Instance.Scene = Gamescene.Level1;
                break;
        }
    }
    #endregion
}
