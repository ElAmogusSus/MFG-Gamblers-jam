using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UITimer : MonoBehaviour
{
    Text text;
    float timer;

    WaveSummoner waveSummoner;

    private void Start()
    {
        text = GetComponent<Text>();
        waveSummoner = FindObjectOfType<WaveSummoner>();
    }

    private void Update()
    {
        if (waveSummoner.wavesStarted && !waveSummoner.wavesEnded)
        {
            timer += Time.deltaTime;
        }
        text.text = ConvertToTimestamp(timer);
    }

    string ConvertToTimestamp(float s)
    {
        int minutes = (int)s / 60;
        int seconds = (int)s % 60;
        if (seconds >= 10)
        {
            return minutes.ToString() + ":" + seconds.ToString();
        }
        else
        {
            return minutes.ToString() + ":0" + seconds.ToString();
        }
    }
}
