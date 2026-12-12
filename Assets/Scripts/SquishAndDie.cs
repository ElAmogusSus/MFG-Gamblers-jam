using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SquishAndDie : MonoBehaviour
{
    public float squishTime;
    private float squishTimer;

    public Vector3 targetScale;

    void Update()
    {
        squishTimer += Time.deltaTime;
        transform.localScale = Vector3.Lerp(Vector3.one, targetScale, squishTimer / squishTime);
        if (squishTimer > squishTime)
        {
            Destroy(gameObject);
        }
    }
}
