using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorObject : MonoBehaviour
{
    public float maxEnergy;
    public float energy;
    public float energyConsumptionRate;

    public float invincibilityTime;
    public float invincibilityTimer;

    Rigidbody2D rigidBody2D;

    private Vector3 cursorPosition;
    private Vector3 cursorWorldPosition;
    private Vector3 lastPosition;

    private RaycastHit2D[] castResults = new RaycastHit2D[50];

    void Start()
    {
        rigidBody2D = GetComponent<Rigidbody2D>();
        Cursor.visible = false;
    }

    void Update()
    {
        UpdateEnergy();
        UpdateInvincibility();
    }

    private void FixedUpdate()
    {
        ReadMousePosition();
        UpdatePosition();
    }

    public void UpdateEnergy()
    {
        energy -= Time.deltaTime * energyConsumptionRate;
        if (energy < 0)
        {
            // TODO: Game over
        }
    }

    public void UpdateInvincibility()
    {
        invincibilityTimer -= Time.deltaTime;

    }

    public void UpdatePosition()
    {
        rigidBody2D.MovePosition(cursorWorldPosition);
    }

    public void ReadMousePosition()
    {
        cursorPosition = Input.mousePosition;
        cursorWorldPosition = Camera.main.ScreenToWorldPoint(cursorPosition);
        cursorWorldPosition = new Vector3(cursorWorldPosition.x, cursorWorldPosition.y, 0f);
        CheckInBetweenCollisions();
        lastPosition = cursorWorldPosition;
    }

    public void CheckInBetweenCollisions()
    {
        Vector2 direction = (cursorWorldPosition - lastPosition).normalized;
        float distance = Vector2.Distance(cursorWorldPosition, lastPosition);
        rigidBody2D.Cast(direction, castResults, distance);

        foreach (RaycastHit2D hit in castResults)
        {
            Collider2D collider = hit.collider;
            if (collider == null)
            {
                continue;
            }
            if (collider.CompareTag("Coin"))
            {
                Coin coin = collider.GetComponent<Coin>();
                GainEnergy(coin.recoveryAmount);
                Destroy(collider.gameObject);
            }
            if (collider.CompareTag("Hazard"))
            {
                if (invincibilityTimer > 0)
                {
                    return;
                }
                Hazard hazard = collider.GetComponent<Hazard>();
                LoseEnergy(hazard.damage);
                invincibilityTimer = invincibilityTime;
            }
        }
    }

    public void GainEnergy(float amount)
    {
        if ((energy + amount) > maxEnergy)
        {
            energy = maxEnergy;
        }
        else
        {
            energy += amount;
        }
    }

    public void LoseEnergy(float amount)
    {
        energy -= amount;
    }

    //private void OnTriggerEnter2D(Collider2D collider)
    //{
    //    if (collider.CompareTag("Coin"))
    //    {
    //        Coin coin = collider.GetComponent<Coin>();
    //        GainEnergy(coin.recoveryAmount);
    //        Destroy(collider.gameObject);
    //    }
    //
    //    if (collider.CompareTag("Hazard"))
    //    {
    //        if (invincibilityTimer > 0)
    //        {
    //            return;
    //        }
    //        Hazard hazard = collider.GetComponent<Hazard>();
    //        LoseEnergy(hazard.damage);
    //        invincibilityTimer = invincibilityTime;
    //    }
    //}
}
