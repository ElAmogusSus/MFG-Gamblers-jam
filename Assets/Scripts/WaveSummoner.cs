using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class WaveSummoner : MonoBehaviour
{
    WaveRegistry waveRegistry;
    List<WaveData> waves;
    [HideInInspector] public bool wavesStarted = false;
    [SerializeField] int currentWave = 0;

    public AudioClip arrowSpawn;
    public AudioClip laserSpawn;

    float margin = 1.25f;
    float topX;
    float topY;
    float bottomX;
    float bottomY; 

    public HazardPool arrowPool;
    private int arrowsToSpawn;
    public float arrowSpawnTime;
    private float arrowTimer;

    public HazardPool bombPool;
    private int bombsToSpawn;
    public float bombSpawnTime;
    private float bombTimer;

    public HazardPool laserPool;
    public HazardPool wLaserPool;
    private int lasersToSpawn;
    public float laserSpawnTime;
    private float laserTimer;

    void Start()
    {
        waveRegistry = GetComponent<WaveRegistry>();
        waves = waveRegistry.waves;

        topX = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height)).x;
        topY = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height)).y;
        bottomX = Camera.main.ScreenToWorldPoint(new Vector2(0, 0)).x;
        bottomY = Camera.main.ScreenToWorldPoint(new Vector2(0, 0)).y;
    }

    public void LoadWaveData(WaveData data)
    {
        arrowSpawnTime = data.arrowSpawnTime;

        bombSpawnTime = data.bombSpawnTime;

        laserSpawnTime = data.laserSpawnTime;
    }

    public IEnumerator RunAllWaves()
    {
        wavesStarted = true;
        foreach (WaveData wave in waves)
        {
            StartCurrentWave();
            yield return new WaitForSeconds(waves[currentWave].waveLengthSeconds);
            currentWave++;
        }
        // TODO: win
    }

    public void StartCurrentWave()
    {
        LoadWaveData(waves[currentWave]);
    }

    void Update()
    {
        UpdateTimers();
        if (arrowSpawnTime != 0)
        {
            TrySpawnArrow();
        }
        if (bombSpawnTime != 0)
        {
            TrySpawnBomb();
        }
        if (laserSpawnTime !=0)
        {
            TrySpawnLaser();
        }
    }

    void UpdateTimers()
    {
        if (arrowSpawnTime != 0) arrowTimer += Time.deltaTime; else arrowTimer = 0;
        if (bombSpawnTime != 0) bombTimer += Time.deltaTime; else bombTimer = 0;
        if (laserSpawnTime != 0) laserTimer += Time.deltaTime; else laserTimer = 0;
    }

    void TrySpawnArrow()
    {
        if (arrowTimer > arrowSpawnTime)
        {
            arrowsToSpawn = (int)(arrowTimer / arrowSpawnTime);
            arrowTimer = 0;
            for (int i = 0; i < arrowsToSpawn; i++)
            {
                SpawnArrowEdge();
                SFXManager.instance.Play(arrowSpawn, 0.55f);
            }
        }
    }
    void TrySpawnBomb()
    {
        if (bombTimer > bombSpawnTime)
        {
            bombsToSpawn = (int)(bombTimer / bombSpawnTime);
            bombTimer = 0;
            for (int i = 0; i < bombsToSpawn; i++)
            {
                SpawnBombCenter();
            }
        }
    }

    void TrySpawnLaser()
    {
        if (laserTimer > laserSpawnTime)
        {
            lasersToSpawn = (int)(laserTimer / laserSpawnTime);
            laserTimer = 0;
            for (int i = 0; i < lasersToSpawn; i++)
            {
                SpawnLaserEdge();
                SFXManager.instance.Play(laserSpawn, 0.35f);
            }
        }
    }

    void SpawnBombCenter()
    {
        Hazard bomb = bombPool.pool.Get().GetComponent<Hazard>();
        HExplosive bombBehaviour = bomb.GetComponent<HExplosive>();

        bomb.transform.position = new Vector3(Random.Range(bottomX + margin, topX - margin), Random.Range(bottomY + margin/2, topY - margin/2), 0);
    }

    void SpawnArrowEdge()
    {
        Hazard arrow = arrowPool.pool.Get().GetComponent<Hazard>();
        HGoForwards arrowBehaviour = arrow.GetComponent<HGoForwards>();
        arrowBehaviour.direction = Vector3.zero;
        arrowBehaviour.startZ = 0;

        float x = 0;
        float y = 0;

        Vector3 direction = Vector3.zero;
        float steepness = 0.5f;

        int randomEdge = Random.Range(0, 4);
        switch (randomEdge)
        {
            // Top to bottom, left to right
            case 0:
                x = Random.Range(bottomX + margin, topX - margin);
                y = topY + margin;
                direction = new Vector3(Random.Range(-steepness, steepness), -1, 0);
                break;
            case 1:
                x = bottomX - margin;
                y = Random.Range(bottomY + margin, topY - margin);
                direction = new Vector3(1, Random.Range(-steepness, steepness), 0);
                break;
            case 2:
                x = topX + margin;
                y = Random.Range(bottomY + margin, topY - margin);
                direction = new Vector3(-1, Random.Range(-steepness, steepness), 0);
                break;
            case 3:
                x = Random.Range(bottomX + margin, topX - margin);
                y = bottomY - margin;
                direction = new Vector3(Random.Range(-steepness, steepness), 1, 0);
                break;
        }
        arrow.transform.position = new Vector3(x, y, 0);
        arrowBehaviour.direction = direction;
        arrowBehaviour.RestartDirection(); // OnEnable triggers before randomizing values (i think?) TODO: check that out
    }

    void SpawnLaserEdge()
    {
        Hazard laser = laserPool.pool.Get().GetComponent<Hazard>();

        HTileExtend warner = wLaserPool.pool.Get().GetComponent<HTileExtend>();
        HTileExtend laserBehaviour = laser.GetComponent<HTileExtend>();

        laserBehaviour.direction = Vector3.zero;
        warner.direction = Vector3.zero;

        float x = 0;
        float y = 0;

        Vector3 direction = Vector3.zero;
        float steepness = 0.5f;

        int randomEdge = Random.Range(0, 4);
        switch (randomEdge)
        {
            // Top to bottom, left to right
            case 0:
                x = Random.Range(bottomX + margin, topX - margin);
                y = topY + margin;
                direction = new Vector3(Random.Range(-steepness, steepness), -1, 0);
                break;
            case 1:
                x = bottomX - margin;
                y = Random.Range(bottomY + margin, topY - margin);
                direction = new Vector3(1, Random.Range(-steepness, steepness), 0);
                break;
            case 2:
                x = topX + margin;
                y = Random.Range(bottomY + margin, topY - margin);
                direction = new Vector3(-1, Random.Range(-steepness, steepness), 0);
                break;
            case 3:
                x = Random.Range(bottomX + margin, topX - margin);
                y = bottomY - margin;
                direction = new Vector3(Random.Range(-steepness, steepness), 1, 0);
                break;
        }
        Vector3 randomizedPoint = new Vector3(x, y, 0);

        laserBehaviour.origin = randomizedPoint;
        warner.origin = randomizedPoint;
        laserBehaviour.direction = direction;
        warner.direction = direction;

        laserBehaviour.waitTime = warner.stayTime;
    }
}
