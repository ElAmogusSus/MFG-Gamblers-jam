using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Screenshake : MonoBehaviour
{
    public bool start = false;
    public AnimationCurve curve;
    public float duration;

    void Update()
    {
        if (start)
        {
            start = false;
            StartCoroutine(Shaking());
        }
    }

    public void Shake()
    {
        start = true;
    }

    private IEnumerator Shaking()
    {
        Vector3 startPosition = transform.position;
        Debug.Log($"Start position: {startPosition}");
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
        Debug.Log($"Start position: {startPosition}");
    }
}
