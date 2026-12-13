using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class CoinSpawner : MonoBehaviour
{
    public ObjectPool<Coin> coinPool;

    public Coin coinPrefab;
    public float coinSpawnTime;
    private float timer;
    public int maxCoinsAtOnce;
    private float coinCount;

    WaveSummoner waveSummoner;

    private void Awake()
    {
        coinPool = new ObjectPool<Coin>(
            createFunc: SpawnCoin,
            actionOnGet: OnGet,
            actionOnRelease: OnRelease,
            actionOnDestroy: OnDestroyItem,
            collectionCheck: true,   // helps catch double-release mistakes
            defaultCapacity: 10,
            maxSize: 50
        );
    }

    private void Start()
    {
        waveSummoner = FindObjectOfType<WaveSummoner>();
    }
    void Update()
    {
        if (waveSummoner.won)
        {
            return;
        }
        timer += Time.deltaTime;
        if (coinCount == maxCoinsAtOnce || !waveSummoner.wavesStarted)
        {
            timer = 0;
        }
        if (timer > coinSpawnTime)
        {
            coinPool.Get();
            timer = 0;
            coinCount++;
        }
    }

    private Coin SpawnCoin()
    {
        Vector2 randomPosition = Camera.main.ScreenToWorldPoint(new Vector2(Random.Range(0, Screen.width), Random.Range(0, Screen.height)));
        return Instantiate(coinPrefab, randomPosition, Quaternion.identity);
    }

    private void OnGet(Coin pooledCoin)
    {
        Vector2 randomPosition = Camera.main.ScreenToWorldPoint(new Vector2(Random.Range(0, Screen.width), Random.Range(0, Screen.height)));
        pooledCoin.transform.position = randomPosition;
        pooledCoin.gameObject.SetActive(true);
    }

    private void OnRelease(Coin pooledCoin)
    {
        pooledCoin.gameObject.SetActive(false);
        coinCount--;
    }

    private void OnDestroyItem(Coin pooledCoin)
    {
        Destroy(pooledCoin.gameObject);
    }
}

