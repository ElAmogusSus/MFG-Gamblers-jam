using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorObject : MonoBehaviour
{
    public float maxEnergy;
    public float energy;
    public float energyConsumptionRate;

    public float invincibilityTime;
    private float invincibilityTimer;

    Rigidbody2D rigidBody2D;
    SpriteRenderer spriteRenderer;

    private Vector3 cursorPosition;
    private Vector3 cursorWorldPosition;
    private Vector3 lastPosition;

    private RaycastHit2D[] castResults = new RaycastHit2D[50];

    public GameObject coinParticles;
    public GameObject hurtParticles;
    public GameObject deathParticles;

    WaveSummoner waveSummoner;
    CoinSpawner coinSpawner;
    public GameObject batterySquishEffect;
    Shaker screenshake;
    public Shaker energyBar;

    public AudioClip hurt;
    public AudioClip die;
    public AudioClip pickupBattery;

    void Start()
    {
        rigidBody2D = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        Cursor.visible = false;

        coinSpawner = FindObjectOfType<CoinSpawner>();
        screenshake = Camera.main.GetComponent<Shaker>();
        invincibilityTimer = invincibilityTime;
        waveSummoner = FindObjectOfType<WaveSummoner>();
    }

    void Update()
    {
        if (waveSummoner.wavesStarted)
        {
            UpdateEnergy();
        }
        UpdateInvincibility();
    }

    private void FixedUpdate()
    {
        ReadMousePosition();
        UpdatePosition();
    }

    public void UpdateEnergy()
    {
        if (!waveSummoner.won)
        {
            energy -= Time.deltaTime * energyConsumptionRate;
        }
        if (energy < 0)
        {
            SFXManager.instance.Play(die);
            waveSummoner.wavesEnded = true;
            Instantiate(deathParticles, transform.position, Quaternion.identity);
            waveSummoner.OverrideWaves();
            Destroy(gameObject);
            // TODO: Game over
        }
    }

    public void UpdateInvincibility()
    {
        invincibilityTimer += Time.deltaTime;
        if (invincibilityTimer <= invincibilityTime)
        {
            spriteRenderer.color = Color.Lerp(Color.white, Color.black, Mathf.Abs(Mathf.Sin(7*invincibilityTimer))/2);
        }
        else
        {
            spriteRenderer.color = Color.white;
        }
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
        int hitCount = rigidBody2D.Cast(direction, castResults, distance);

        List<Coin> coinsToRelease = new List<Coin>();

        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit2D hit = castResults[i];
            Collider2D collider = hit.collider;
            if (collider == null)
            {
                continue;
            }
            if (collider.CompareTag("Coin"))
            {
                Coin coin = collider.GetComponent<Coin>();
                if (coin != null)
                {
                    GainEnergy(coin.recoveryAmount);
                    Instantiate(coinParticles, coin.gameObject.transform.position, Quaternion.identity);
                    Instantiate(batterySquishEffect, coin.gameObject.transform.position, Quaternion.identity);
                    energyBar.Shake();
                    SFXManager.instance.Play(pickupBattery, 0.7f);

                    coinsToRelease.Add(coin);
                }
            }
            if (collider.CompareTag("Hazard"))
            {
                if (invincibilityTimer <= invincibilityTime)
                {
                    continue;
                }
                Hazard hazard = collider.GetComponent<Hazard>();
                LoseEnergy(hazard.damage);

                screenshake.Shake();
                Instantiate(hurtParticles, transform.position, Quaternion.identity);
                SFXManager.instance.Play(hurt);

                invincibilityTimer = 0;
            }
            if (collider.CompareTag("Startup"))
            {
                StartCoroutine(waveSummoner.RunAllWaves());

                Instantiate(coinParticles, collider.gameObject.transform.position, Quaternion.identity);
                Instantiate(batterySquishEffect, collider.gameObject.transform.position, Quaternion.identity);
                energyBar.Shake();
                SFXManager.instance.Play(pickupBattery, 1.2f, 1.5f,0.7f);

                Destroy(collider.gameObject);
            }
        }

        foreach (Coin coin in coinsToRelease)
        {
            coinSpawner.coinPool.Release(coin);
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
}
