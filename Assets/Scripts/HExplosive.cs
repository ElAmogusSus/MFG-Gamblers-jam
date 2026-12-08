using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HExplosive : MonoBehaviour
{
    public string explosionPoolTag;
    HazardPool explosionPool;
    Hazard hazard;

    public float fuseTime;
    private float timer;

    void Start()
    {
        hazard = GetComponent<Hazard>();
        HazardPool[] pools = FindObjectsByType<HazardPool>(FindObjectsSortMode.None);
        foreach (HazardPool pool in pools)
        {
            if (pool.tag == explosionPoolTag)
            {
                explosionPool = pool;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > fuseTime)
        {
            Explode();
        }
    }

    private void OnEnable()
    {
        RestartFuse();
    }

    public void RestartFuse()
    {
        timer = 0;
    }

    void Explode()
    {
        GameObject explotion = explosionPool.pool.Get();
        explotion.transform.position = transform.position;
        explotion.GetComponent<Hazard>().damage = hazard.damage;
        hazard.Release();
    }
}
