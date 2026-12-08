using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HTimerDespawn : MonoBehaviour
{
    Hazard hazard;

    public float time;
    float timer;

    void Start()
    {
        hazard = GetComponent<Hazard>();
    }

    private void OnEnable()
    {
        RestartTimer();
    }

    public void RestartTimer()
    {
        timer = 0;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer > time)
        {
            hazard.Release();
        }
    }
}
