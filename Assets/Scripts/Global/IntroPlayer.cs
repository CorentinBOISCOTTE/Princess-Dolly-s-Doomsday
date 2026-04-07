using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using FMODUnity;

public class IntroPlayer_FMOD : MonoBehaviour
{
    private FMOD.Studio.EventInstance audioInstance;
    [field: SerializeField] public EventReference IntroSound { get; private set; }

    void Start()
    {
        GameObject camera = GameObject.Find("Main Camera");
        var videoPlayer = camera.AddComponent<VideoPlayer>();
        
        videoPlayer.url = System.IO.Path.Combine(Application.streamingAssetsPath, "IntroVideo.mp4");
        

        // Config VideoPlayer : pas d'audio intégré
        videoPlayer.audioOutputMode = VideoAudioOutputMode.None;

        // Pas de lecture auto pour pouvoir configurer
        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;
        videoPlayer.frame = 0;
        videoPlayer.aspectRatio = VideoAspectRatio.Stretch;
        videoPlayer.renderMode = VideoRenderMode.CameraNearPlane;
        videoPlayer.targetCameraAlpha = 1.0f;

        // Quand la vidéo se termine, on change de scène
        videoPlayer.loopPointReached += EndReached;

        // Lance directement la lecture vidéo
        videoPlayer.Play();

        // Lance l'audio FMOD en même temps
        audioInstance = RuntimeManager.CreateInstance(IntroSound);
        audioInstance.start();

        Debug.Log("Vidéo et audio FMOD démarrés sans préparation explicite.");
    }

    private void EndReached(VideoPlayer vp)
    {
        // Stoppe l'Event FMOD proprement
        if (audioInstance.isValid())
        {
            audioInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            audioInstance.release();
        }

        // Change de scène
        SceneManager.LoadScene(1);
    }

    void OnDestroy()
    {
        if (audioInstance.isValid())
        {
            audioInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            audioInstance.release();
        }
    }
}