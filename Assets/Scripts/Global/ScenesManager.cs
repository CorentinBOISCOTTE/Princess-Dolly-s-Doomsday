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
        AudioManager.instance.Cleanup();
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
                AudioManager.instance.InitAmbient(FMODEvents.instance.ambMenu);
                AudioManager.instance.InitMusic(FMODEvents.instance.musicMenu);
                break;

            case Gamescene.Level1:
                AudioManager.instance.InitAmbient(FMODEvents.instance.ambGame);
                AudioManager.instance.InitMusic(FMODEvents.instance.musicGame);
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
