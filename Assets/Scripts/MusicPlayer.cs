using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    private bool started;
    public float fadeIn;
    private float timer;

    AudioSource audioSource;

    WaveSummoner waveSummoner;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        waveSummoner = FindObjectOfType<WaveSummoner>();
    }

    private void Update()
    {
        started = waveSummoner.wavesStarted;
        if (started)
        {
            timer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(0, 0.8f, timer / fadeIn);
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
    }
}
