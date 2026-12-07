using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Hazard : MonoBehaviour
{
    public HazardPool parentPool;
    public float damage;

    public void Release()
    {
        parentPool.hazardPool.Release(this);
    }
}
