using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    private bool started;
    private bool ended;
    public float fadeIn;
    public float fadeOut;
    private float fadeInTimer;
    private float fadeOutTimer;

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
        ended = waveSummoner.wavesEnded;
        if (ended)
        {
            fadeOutTimer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(0.75f, 0, fadeOutTimer / fadeOut);
            return;
        }
        if (started)
        {
            fadeInTimer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(0, 0.75f, fadeInTimer / fadeIn);
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
    }

    public void PlayerDie()
    {
        ended = true;
    }
}
