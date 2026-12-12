using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIHideBeforeStart : MonoBehaviour
{
    public bool hiddenAtStart;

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
        if (waveSummoner.wavesStarted)
        {
            foreach (Image image in images)
            {
                image.enabled = hiddenAtStart;
            }
            foreach (Text text in texts)
            {
                text.enabled = hiddenAtStart;
            }
            foreach (TMP_Text text in tmpTexts)
            {
                text.enabled = hiddenAtStart;
            }
        }
        else
        {
            foreach (Image image in images)
            {
                image.enabled = !hiddenAtStart;
            }
            foreach (Text text in texts)
            {
                text.enabled = !hiddenAtStart;
            }
            foreach (TMP_Text text in tmpTexts)
            {
                text.enabled = !hiddenAtStart;
            }
        }
    }
}
