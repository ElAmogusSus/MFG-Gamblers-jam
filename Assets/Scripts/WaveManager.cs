using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public HazardPool arrowPool;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    void SpawnArrowEdge()
    {
        Hazard arrow = arrowPool.pool.Get();
        int randomEdge = Random.Range(0, 4);
        float x;
        float y;
        switch (randomEdge)
        {
            // Top to bottom, left to right
            case 0:
                x = Random.Range()
                break;
            case 1:
                break;
            case 2:
                break;
            case 3:
                break;
        }
        arrow.transform.position = 
    }
}
