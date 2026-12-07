using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HOutOfBoundsDespawn : MonoBehaviour
{
    Hazard hazard;

    private void Start()
    {
        hazard = GetComponent<Hazard>();
    }

    void Update()
    {
        float margin = 1.5f;
        float x = transform.position.x;
        float y = transform.position.y;

        float topX = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height)).x;
        float topY = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height)).y;
        float bottomX = Camera.main.ScreenToWorldPoint(new Vector2(0, 0)).x;
        float bottomY = Camera.main.ScreenToWorldPoint(new Vector2(0, 0)).y;

        if (x > topX + margin)
        {
            hazard.Release();
        }
        if (x < bottomX - margin)
        {
            hazard.Release();
        }
        if (y > topY + margin)
        {
            hazard.Release();
        }
        if (y < bottomX - margin)
        {
            hazard.Release();
        }
    }
}
