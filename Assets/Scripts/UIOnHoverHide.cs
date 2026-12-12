using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIOnHoverHide : MonoBehaviour, IPointerExitHandler, IPointerEnterHandler
{
    public float transparency;

    Image[] images;
    Text[] texts;

    void Start()
    {
        images = GetComponentsInChildren<Image>();
        texts = GetComponentsInChildren<Text>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        foreach (Image image in images)
        {
            Color imgColor = image.color;
            image.color = new Color(imgColor.r, imgColor.g, imgColor.b, transparency);
        }
        foreach (Text text in texts)
        {
            Color textColor = text.color;
            text.color = new Color(textColor.r, textColor.g, textColor.b, transparency);
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        foreach (Image image in images)
        {
            Color imgColor = image.color;
            image.color = new Color(imgColor.r, imgColor.g, imgColor.b, 1);
        }
        foreach (Text text in texts)
        {
            Color textColor = text.color;
            text.color = new Color(textColor.r, textColor.g, textColor.b, 1f);
        }
    }
}
