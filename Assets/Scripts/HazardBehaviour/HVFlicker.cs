using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HVFlicker : MonoBehaviour
{
    SpriteRenderer background;
    SpriteRenderer outline;

    float flickTime = 0.25f;
    float flickTimer;

    public AudioClip optionalOnFlickSFX;

    void Start()
    {
        outline = GetComponent<SpriteRenderer>();
        outline.color = Hazard.hazardRed;
        background = transform.GetChild(0).GetComponent<SpriteRenderer>();
        background.color = Hazard.hazardPink;
    }

    void Update()
    {
        flickTimer += Time.deltaTime;
        if (flickTimer > flickTime)
        {
            flickTimer = 0;
            Flick(background);
            SFXManager.instance.Play(optionalOnFlickSFX, 0.4f);
        }
    }

    void Flick(SpriteRenderer sr)
    {
        if (sr.color == Hazard.hazardRed)
        {
            sr.color = Hazard.hazardPink;
        }
        else
        {
            sr.color = Hazard.hazardRed;
        }
    }
}
