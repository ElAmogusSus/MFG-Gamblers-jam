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
        float margin = 5;
        float x = transform.position.x;
        float y = transform.position.y;
        if (x > Screen.width + margin)
        {
            hazard.Release();
        }
        if (x < -margin)
        {
            hazard.Release();
        }
        if (y > Screen.height + margin)
        {
            hazard.Release();
        }
        if (y < -margin)
        {
            hazard.Release();
        }
    }
}
