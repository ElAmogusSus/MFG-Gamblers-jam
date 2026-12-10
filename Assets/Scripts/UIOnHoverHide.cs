using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIOnHoverHide : MonoBehaviour, IPointerExitHandler, IPointerEnterHandler
{
    Image[] images;

    void Start()
    {
        images = GetComponentsInChildren<Image>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        foreach (Image image in images)
        {
            Color imgColor = image.color;
            image.color = new Color(imgColor.r, imgColor.g, imgColor.b, 0.2f);
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        foreach (Image image in images)
        {
            Color imgColor = image.color;
            image.color = new Color(imgColor.r, imgColor.g, imgColor.b, 1);
        }
    }
}
