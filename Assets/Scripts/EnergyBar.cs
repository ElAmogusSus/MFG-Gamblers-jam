using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnergyBar : MonoBehaviour
{
    CursorObject player;
    Image fillImage;

    void Start()
    {
        fillImage = GetComponent<Image>();

        player = FindObjectOfType<CursorObject>();
    }

    void Update()
    {
        fillImage.fillAmount = player.energy / player.maxEnergy;
    }
}
