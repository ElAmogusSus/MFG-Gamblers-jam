using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent (typeof(SpriteRenderer))]

public class HTileExtend : MonoBehaviour
{
    public Vector3 origin;
    public Vector3 direction;
    private float currentLength;

    private SpriteRenderer[] spriteRenderers;
    private BoxCollider2D collider;

    private float maxFillDistance;
    public float margin = 2;

    public float waitTime;
    private float waitTimer;
    public float fillTime;
    private float fillTimer;
    public float stayTime;
    private float stayTimer;
    public float shrinkTime;
    private float shrinkTimer;

    private bool swapped;

    private void Start()
    {
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        collider = GetComponent<BoxCollider2D>();
        maxFillDistance = Vector2.Distance(Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height)), Camera.main.ScreenToWorldPoint(new Vector3(0, 0)))*2 + margin;
        Debug.Log(maxFillDistance);
    }

    private void OnEnable()
    {
        transform.position = new Vector3(1000, 1000, 1000);
        swapped = false;

        waitTimer = 0;
        fillTimer = 0;
        stayTimer = 0;
        shrinkTimer = 0;

        HDTimer timerDespawn = GetComponent<HDTimer>();
        if (timerDespawn != null)
        {
            timerDespawn.time = waitTime + fillTime + stayTime + shrinkTime;
        }
    }

    private void Update()
    {
        waitTimer += Time.deltaTime;
        if (waitTimer <= waitTime)
        {
            return;
        }

        fillTimer += Time.deltaTime;
        if (fillTimer <= fillTime)
        {
            currentLength = (fillTimer / fillTime) * maxFillDistance;
            if (fillTime == 0) currentLength = maxFillDistance;
            GrowTo(currentLength);
            return;
        }

        stayTimer += Time.deltaTime;
        if (stayTimer <= stayTime)
        {
            if (!swapped)
            {
                SwapOriginDirection();
            }
            return;
        }

        shrinkTimer += Time.deltaTime;
        if (shrinkTimer <= shrinkTime)
        {
            currentLength = (1f - (shrinkTimer / shrinkTime)) * maxFillDistance;
            if (shrinkTime == 0) currentLength = 0;
            GrowTo(currentLength);
        }
    }

    void GrowTo(float length)
    {
        Vector2 size = spriteRenderers[0].size;
        foreach (SpriteRenderer spriteRenderer in spriteRenderers)
        {
            spriteRenderer.size = new Vector2(length, size.y);
        }
        if (collider != null)
        {
            collider.size = new Vector2(length, size.y);
        }

        transform.right = direction.normalized;
        transform.position = origin + (direction.normalized * (length / 2));
    }

    void SwapOriginDirection()
    {
        swapped = true;
        origin = origin + (direction.normalized * currentLength);
        direction = -direction;
    }
}
