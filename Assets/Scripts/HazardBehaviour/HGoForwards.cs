using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class HGoForwards : MonoBehaviour
{
    public float speed;
    public float startZ;
    public Vector3 direction;

    Rigidbody2D rigidbody2D;

    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        RestartDirection();
    }

    public void RestartDirection()
    {
        direction = new Vector3(direction.x, direction.y, 0);
        if (startZ != 0)
        {
            transform.eulerAngles = new Vector3(0, 0, startZ);
        }
        else
        {
            transform.up = ((transform.position + direction) - transform.position).normalized;
        }
    }

    void Update()
    {
        rigidbody2D.velocity = (transform.up).normalized * speed;
    }
}
