using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class HGoForwards : MonoBehaviour
{
    public float speed;
    public float startZ;
    public Vector3 targetPosition;

    Rigidbody2D rigidbody2D;

    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        RestartDirection();
    }

    private void OnDisable()
    {
        transform.position = new Vector3(1000, 1000);
    }

    public void RestartDirection()
    {
        targetPosition = new Vector3(targetPosition.x, targetPosition.y, 0);
        if (startZ != 0)
        {
            transform.eulerAngles = new Vector3(0, 0, startZ);
        }
        else
        {
            transform.up = ((transform.position + targetPosition) - transform.position).normalized;
        }
    }

    void Update()
    {
        rigidbody2D.velocity = (transform.up).normalized * speed;
    }
}
