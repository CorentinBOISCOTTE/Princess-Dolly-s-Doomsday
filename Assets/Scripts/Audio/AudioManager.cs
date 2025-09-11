using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Settings")]
    [Range(0f, 1f)] public float MasterVolume = 0.5f;
    [Range(0f, 1f)] public float MusicVolume = 0.5f;
    [Range(0f, 1f)] public float AmbientVolume = 0.5f;
    [Range(0f, 1f)] public float SFXVolume = 0.5f;
    
    
    private Bus m_masterBus;
    private Bus m_musicBus;
    private Bus m_ambientBus;
    private Bus m_sfxBus;
    
    private List<EventInstance> m_eventInstances = new List<EventInstance>();
    private List<StudioEventEmitter> m_eventEmitters = new List<StudioEventEmitter>();
    
    private EventInstance m_ambientEventInstance;
    private EventInstance m_musicEventInstance;
    
    public static AudioManager instance { get; private set; }


    private void Awake()
    {
        if (instance)
            Debug.LogError("There are multiple instances of AudioManager in the scene!");
        
        instance = this;
        
        m_masterBus = RuntimeManager.GetBus("bus:/");
        m_musicBus = RuntimeManager.GetBus("bus:/Music/");
        m_ambientBus = RuntimeManager.GetBus("bus:/Ambient/");
        m_sfxBus = RuntimeManager.GetBus("bus:/SFX/");
    }


    private void Start()
    {
        InitAmbient(FMODEvents.instance.ambience);
        InitMusic(FMODEvents.instance.music);
    }


    private void InitAmbient(EventReference ambientEventRef)
    {
        m_ambientEventInstance = CreateEventInstance(ambientEventRef);
        m_ambientEventInstance.start();
    }


    private void InitMusic(EventReference musicEventRef)
    {
        m_musicEventInstance = CreateEventInstance(musicEventRef);
        m_musicEventInstance.start();
    }


    public void SetAmbientParam(string paramName, float paramValue)
    {
        m_ambientEventInstance.setParameterByName(paramName, paramValue);
    }


    /*public void SetMusicArea(MusicArea area)
    {
        m_musicEventInstance.setParameterByName("area", (float)area);
    }*/


    public void PlaySingleTime(EventReference soundToPlay, Vector3 worldPos)
    {
        RuntimeManager.PlayOneShot(soundToPlay, worldPos);
    }


    public EventInstance CreateEventInstance(EventReference eventRef)
    {
        EventInstance newInstance = RuntimeManager.CreateInstance(eventRef);
        m_eventInstances.Add(newInstance);
        
        return newInstance;
    }


    public StudioEventEmitter InitEventEmitter(EventReference eventRef, GameObject emitterObj)
    {
        StudioEventEmitter emitter = emitterObj.GetComponent<StudioEventEmitter>();
        emitter.EventReference = eventRef;
        m_eventEmitters.Add(emitter);
        
        return emitter;
    }
    
    
    private void Cleanup()
    {
        foreach (EventInstance eventInstance in m_eventInstances)
        {
            eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            eventInstance.release();
        }
        
        foreach (StudioEventEmitter emitter in m_eventEmitters)
            emitter.Stop();
    }


    private void OnDestroy()
    {
        Cleanup();
    }
}