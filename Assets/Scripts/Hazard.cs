using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Hazard : MonoBehaviour
{
    [HideInInspector] public HazardPool parentPool;
    public float damage;

    public void Release()
    {
        if (isActiveAndEnabled)
        {
            parentPool.pool.Release(this.gameObject);
        }
    }
}
