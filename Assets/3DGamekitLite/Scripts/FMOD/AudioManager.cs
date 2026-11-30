using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using STOP_MODE = FMOD.Studio.STOP_MODE;

[System.Serializable]
public struct MyStruct
{
    public EventReference eventReference;
    public GameObject gameObject;
    public StudioEventEmitter studioEventEmitter;
    public int eventNumber;
}

public class AudioManager : MonoBehaviour
{
    [Header("FMOD references")]
    public MyStruct myStruct;
    public MyStruct[] myStructArray;
    private EventInstance eventInstance;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        eventInstance = RuntimeManager.CreateInstance(myStructArray[myStruct.eventNumber].eventReference);
        eventInstance.start();
    }

    // Update is called once per frame
    void Update()
    {
        foreach(MyStruct temp in myStructArray)
        {

        }
    }
}
 