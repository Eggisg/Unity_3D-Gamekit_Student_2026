using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class AudioTrigger : MonoBehaviour
{
    private void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("DONT TOUCH ME!!");
        
    }
}
