using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIHideBeforeStart : MonoBehaviour
{
    public bool hiddenAtStart;
    public bool hiddenDuring;
    public bool hiddenAtEnd;

    WaveSummoner waveSummoner;

    Text[] texts;
    TMP_Text[] tmpTexts;
    Image[] images;

    void Start()
    {
        waveSummoner = FindObjectOfType<WaveSummoner>();

        images = GetComponentsInChildren<Image>();
        texts = GetComponentsInChildren<Text>();
        tmpTexts = GetComponentsInChildren<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        bool started = waveSummoner.wavesStarted;
        bool ended = waveSummoner.wavesEnded;
        bool during = !ended && started;

        if (ended && hiddenAtEnd)
        {
            hideEverything();
            return;
        }
        if (ended && !hiddenAtEnd)
        {
            ShowEverything();
            return;
        }
        if (during && hiddenDuring)
        {
            hideEverything();
            return;
        }
        if (during && !hiddenDuring)
        {
            ShowEverything();
            return;
        }
        if (!started && hiddenAtStart)
        {
            hideEverything();
            return;
        }
        if (!started && !hiddenAtStart)
        {
            ShowEverything();
            return;
        }
    }

    void hideEverything()
    {
        foreach (Image image in images)
        {
            image.enabled = false;
        }
        foreach (Text text in texts)
        {
            text.enabled = false;
        }
        foreach (TMP_Text text in tmpTexts)
        {
            text.enabled = false;
        }
    }

    void ShowEverything()
    {
        foreach (Image image in images)
        {
            image.enabled = true;
        }
        foreach (Text text in texts)
        {
            text.enabled = true;
        }
        foreach (TMP_Text text in tmpTexts)
        {
            text.enabled = true;
        }
    }
}
