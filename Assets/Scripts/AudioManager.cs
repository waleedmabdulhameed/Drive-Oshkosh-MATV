using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Soundtracks:")]
    [SerializeField] private AudioClip engineRunningSFX;
    [SerializeField] private AudioClip engineStartSFX;
    [SerializeField] private AudioClip reflectorSFX;

    private VehicleDrivingConfig myVDC;
    private AudioSource myAudioSource;
    private AudioSource reflectorAudioSource;

    private void Start()
    {
        myVDC = FindFirstObjectByType<VehicleDrivingConfig>();
        myAudioSource = GetComponent<AudioSource>();
        if (myAudioSource == null)
        {
            myAudioSource = gameObject.AddComponent<AudioSource>();
            myAudioSource.spatialBlend = 1f;
        }
    }

    public void PlayEngineStartSound()
    {
        myAudioSource.PlayOneShot(engineStartSFX);
        myAudioSource.loop = false;
        myAudioSource.playOnAwake = false;
    }

    public void PlayReflectorSound()
    {
        if (reflectorAudioSource == null)
        {
            reflectorAudioSource = gameObject.AddComponent<AudioSource>();
            reflectorAudioSource.loop = true;
            reflectorAudioSource.playOnAwake = false;
            reflectorAudioSource.spatialBlend = 1f;
        }
        if (!reflectorAudioSource.isPlaying)
        {
            reflectorAudioSource.clip = reflectorSFX;
            reflectorAudioSource.Play();
        }
    }
    public void StopReflectorSound()
    {
        reflectorAudioSource.Stop();
    }
}
