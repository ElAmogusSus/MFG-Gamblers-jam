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

    public AudioClip explosionSFX;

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
        GameObject explosion = explosionPool.pool.Get();
        explosion.transform.position = transform.position;
        explosion.transform.eulerAngles = new Vector3(0, 0, Random.Range(0f, 360f));
        explosion.GetComponent<Hazard>().damage = hazard.damage;
        SFXManager.instance.Play(explosionSFX, 0.85f);
        hazard.Release();
    }
}
