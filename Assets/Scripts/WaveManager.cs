using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public bool spawnArrows;
    public HazardPool arrowPool;
    private int arrowsToSpawn;
    public float arrowSpawnTime;
    private float arrowTimer;


    void Start()
    {
        
    }

    void Update()
    {
        UpdateTimers();
        if (spawnArrows)
        {
            TrySpawnArrow();
        }
    }

    void UpdateTimers()
    {
        arrowTimer += Time.deltaTime;
    }

    void TrySpawnArrow()
    {
        if (arrowTimer > arrowSpawnTime)
        {
            arrowsToSpawn = (int)(arrowTimer / arrowSpawnTime);
            arrowTimer = 0;
            for (int i = 0; i < arrowsToSpawn; i++)
            {
                SpawnArrowEdge();
            }
        }
    }

    void SpawnArrowEdge()
    {
        Hazard arrow = arrowPool.pool.Get().GetComponent<Hazard>();
        HGoForwards arrowBehaviour = arrow.GetComponent<HGoForwards>();
        arrowBehaviour.direction = Vector3.zero;
        arrowBehaviour.startZ = 0;

        float x = 0;
        float y = 0;
        Vector3 direction = Vector3.zero;
        float steepness = 0.5f;

        float margin = 1.25f;
        float topX = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height)).x;
        float topY = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height)).y;
        float bottomX = Camera.main.ScreenToWorldPoint(new Vector2(0, 0)).x;
        float bottomY = Camera.main.ScreenToWorldPoint(new Vector2(0, 0)).y;

        int randomEdge = Random.Range(0, 4);
        switch (randomEdge)
        {
            // Top to bottom, left to right
            case 0:
                x = Random.Range(bottomX + margin, topX - margin);
                y = topY + margin;
                direction = new Vector3(Random.Range(-steepness, steepness), -1, 0);
                break;
            case 1:
                x = bottomX - margin;
                y = Random.Range(bottomY + margin, topY - margin);
                direction = new Vector3(1, Random.Range(-steepness, steepness), 0);
                break;
            case 2:
                x = topX + margin;
                y = Random.Range(bottomY + margin, topY - margin);
                direction = new Vector3(-1, Random.Range(-steepness, steepness), 0);
                break;
            case 3:
                x = Random.Range(bottomX + margin, topX - margin);
                y = bottomY - margin;
                direction = new Vector3(Random.Range(-steepness, steepness), 1, 0);
                break;
        }
        arrow.transform.position = new Vector3(x, y, 0);
        arrowBehaviour.direction = direction;
        arrowBehaviour.RestartDirection();
    }
}
