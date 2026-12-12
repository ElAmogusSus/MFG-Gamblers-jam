using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public GameObject audioObject;
    public static SFXManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }
    public void Play(AudioClip clip)
    {
        GameObject audioInstance = Instantiate(audioObject, transform.position, Quaternion.identity);
        AudioSource audio = audioInstance.GetComponent<AudioSource>();
        audio.clip = clip;
        audio.pitch = Random.Range(0.9f, 1.1f);
        audio.Play();
    }

    public void Play(AudioClip clip, float volume)
    {
        GameObject audioInstance = Instantiate(audioObject, transform.position, Quaternion.identity);
        AudioSource audio = audioInstance.GetComponent<AudioSource>();
        audio.clip = clip;
        audio.pitch = Random.Range(0.9f, 1.1f);
        audio.volume *= volume;
        audio.Play();
    }

    public void Play(AudioClip clip, float minPitch, float maxPitch)
    {
        GameObject audioInstance = Instantiate(audioObject, transform.position, Quaternion.identity);
        AudioSource audio = audioInstance.GetComponent<AudioSource>();
        audio.clip = clip;
        audio.pitch = Random.Range(minPitch, maxPitch);
        audio.Play();
    }

    public void Play(AudioClip clip, float minPitch, float maxPitch, float volume)
    {
        GameObject audioInstance = Instantiate(audioObject, transform.position, Quaternion.identity);
        AudioSource audio = audioInstance.GetComponent<AudioSource>();
        audio.clip = clip;
        audio.pitch = Random.Range(minPitch, maxPitch);
        audio.volume *= volume;
        audio.Play();
    }
}
