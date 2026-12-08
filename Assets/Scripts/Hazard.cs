using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Hazard : MonoBehaviour
{
    public static Color hazardRed = new Color(236/256f, 35/256f, 35/256f);
    public static Color hazardPink = new Color(255/256f, 138/256f, 138/256f);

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
