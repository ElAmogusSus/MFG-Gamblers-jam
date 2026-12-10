using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shaker : MonoBehaviour
{
    public bool start = false;
    public bool isUI;
    public AnimationCurve curve;
    public float duration;
    Vector3 startPosition;
    RectTransform rectTransform;

    private void Start()
    {
        if (isUI)
        {
            rectTransform = GetComponent<RectTransform>();
            startPosition = Camera.main.ScreenToWorldPoint(rectTransform.anchoredPosition);
        }
        else
        {
            startPosition = transform.position;
        }
    }

    void Update()
    {
        if (start)
        {
            start = false;
            if (!isUI)
            {
                StartCoroutine(Shaking());
            }
            else
            {
                StartCoroutine(UIShaking());
            }
        }
    }

    public void Shake()
    {
        start = true;
    }

    private IEnumerator Shaking()
    {
        float elapsedTime = 0;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float strength = curve.Evaluate(elapsedTime / duration);
            Vector2 randomInsideCircle = Random.insideUnitCircle;
            transform.position = startPosition + new Vector3(randomInsideCircle.x, randomInsideCircle.y, 0) * strength;
            yield return null;
        }

        transform.position = startPosition;
    }
    private IEnumerator UIShaking()
    {
        float elapsedTime = 0;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float strength = curve.Evaluate(elapsedTime / duration);
            Vector2 randomInsideCircle = Random.insideUnitCircle;
            rectTransform.anchoredPosition = Camera.main.WorldToScreenPoint(startPosition + new Vector3(randomInsideCircle.x, randomInsideCircle.y, 0) * strength);
            yield return null;
        }

        rectTransform.anchoredPosition = Camera.main.WorldToScreenPoint(startPosition);
    }
}
