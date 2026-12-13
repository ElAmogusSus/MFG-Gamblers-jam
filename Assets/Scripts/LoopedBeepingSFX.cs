using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoopedBeepingSFX : MonoBehaviour
{
    public List<AudioSource> audioSources;
    float beepVolume = 0.6f;

    int explosiveCount;
    private void Update()
    {
        explosiveCount = FindObjectsByType<HExplosive>(FindObjectsSortMode.None).Length;
        for (int i = 0; i < audioSources.Count; i++)
        {
            audioSources[i].volume = 0;
        }
        if (explosiveCount == 1)
        {
            audioSources[1].volume = beepVolume;
        }
        if (explosiveCount >= 2 && explosiveCount <= 3)
        {
            audioSources[1].volume = beepVolume;
        }
        if (explosiveCount >= 3 && explosiveCount <= 5)
        {
            audioSources[2].volume = beepVolume;
        }
        if (explosiveCount >= 6 && explosiveCount <= 10)
        {
            audioSources[3].volume = beepVolume;
        }
        if (explosiveCount > 10)
        {
            audioSources[4].volume = beepVolume;
        }
    }
}
