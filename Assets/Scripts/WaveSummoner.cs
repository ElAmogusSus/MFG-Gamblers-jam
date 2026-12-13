using System.Collections;
using System.Collections.Generic;
using Unity.VersionControl.Git.ICSharpCode.SharpZipLib.Zip;
using UnityEngine;
using UnityEngine.VFX;

public class WaveSummoner : MonoBehaviour
{
    WaveRegistry waveRegistry;
    List<WaveData> waves;
    [HideInInspector] public bool wavesStarted = false;
    [HideInInspector] public bool wavesEnded = false;
    [HideInInspector] public bool won = false;
    [SerializeField] int currentWave = 0;

    CursorObject player;
    public GameObject winText;
    public GameObject lightningParticle;

    public AudioClip arrowSpawn;
    public AudioClip laserSpawn;
    public AudioClip winMusic;
    private int particlesToSpawn;
    private float particleSpawnTime;
    private float particleTimer;

    float margin = 1.25f;
    float topX;
    float topY;
    float bottomX;
    float bottomY; 

    public HazardPool arrowPool;
    private int arrowsToSpawn;
    public float arrowSpawnTime;
    private float arrowTimer;
    private bool arrowAim;

    public HazardPool bombPool;
    private int bombsToSpawn;
    public float bombSpawnTime;
    private float bombTimer;
    private bool bombAim;

    public HazardPool laserPool;
    public HazardPool wLaserPool;
    private int lasersToSpawn;
    public float laserSpawnTime;
    private float laserTimer;
    private bool laserAim;

    void Start()
    {
        waveRegistry = GetComponent<WaveRegistry>();
        waves = waveRegistry.waves;

        topX = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height)).x;
        topY = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height)).y;
        bottomX = Camera.main.ScreenToWorldPoint(new Vector2(0, 0)).x;
        bottomY = Camera.main.ScreenToWorldPoint(new Vector2(0, 0)).y;

        player = FindObjectOfType<CursorObject>();
    }

    public void LoadWaveData(WaveData data)
    {
        arrowSpawnTime = data.arrowSpawnTime;
        arrowAim = data.arrowAim;
        bombSpawnTime = data.bombSpawnTime;
        bombAim = data.bombAim;
        laserSpawnTime = data.laserSpawnTime;
        laserAim = data.laserAim;
    }
   

    public IEnumerator RunAllWaves()
    {
        wavesStarted = true;
        for (int i = currentWave; i < waves.Count; i++)
        {
            WaveData wave = waves[i];
            StartCurrentWave();
            yield return new WaitForSeconds(waves[currentWave].waveLengthSeconds);
            currentWave++;
        }
        wavesEnded = true;
        won = true;
        particleSpawnTime = 0.2f;
        winText.SetActive(true);
        SFXManager.instance.Play(winMusic, 1, 1.01f);
    }

    public void OverrideWaves()
    {
        StopCoroutine(RunAllWaves());
        arrowSpawnTime = 0;
        bombSpawnTime = 0;
        laserSpawnTime = 0;
    }

    public void StartCurrentWave()
    {
        LoadWaveData(waves[currentWave]);
    }

    void Update()
    {
        UpdateTimers();
        if (won)
        {
            TrySpawnLightningParticles();
            return;
        }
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
        if (won) particleTimer += Time.deltaTime;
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

    void TrySpawnLightningParticles()
    {
        if (particleTimer > particleSpawnTime)
        {
            particlesToSpawn = (int)(particleTimer / particleSpawnTime);
            particleTimer = 0;
            for (int i = 0; i < particlesToSpawn; i++)
            {
                SpawnParticle();
            }
        }
    }

    void SpawnBombCenter()
    {
        Hazard bomb = bombPool.pool.Get().GetComponent<Hazard>();
        HExplosive bombBehaviour = bomb.GetComponent<HExplosive>();

        Vector3 landingPosition = bombAim ? player.transform.position : new Vector3(Random.Range(bottomX + margin / 2, topX - margin / 2), Random.Range(bottomY + margin / 2, topY - margin / 2), 0);

        bomb.transform.position = landingPosition;
    }

    void SpawnParticle()
    {
        Vector3 position = new Vector3(Random.Range(bottomX + margin / 2, topX - margin / 2), Random.Range(bottomY + margin / 2, topY - margin / 2), 0);
        Instantiate(lightningParticle, position, Quaternion.identity);
    }

    void SpawnArrowEdge()
    {
        Hazard arrow = arrowPool.pool.Get().GetComponent<Hazard>();
        HGoForwards arrowBehaviour = arrow.GetComponent<HGoForwards>();
        arrowBehaviour.targetPosition = Vector3.zero;
        arrowBehaviour.startZ = 0;

        float x = 0;
        float y = 0;

        Vector3 randomDirection = Vector3.zero;
        float steepness = 0.5f;

        int randomEdge = Random.Range(0, 4);
        switch (randomEdge)
        {
            // Top to bottom, left to right
            case 0:
                x = Random.Range(bottomX + margin, topX - margin);
                y = topY + margin;
                randomDirection = new Vector3(Random.Range(-steepness, steepness), -1, 0);
                break;
            case 1:
                x = bottomX - margin;
                y = Random.Range(bottomY + margin, topY - margin);
                randomDirection = new Vector3(1, Random.Range(-steepness, steepness), 0);
                break;
            case 2:
                x = topX + margin;
                y = Random.Range(bottomY + margin, topY - margin);
                randomDirection = new Vector3(-1, Random.Range(-steepness, steepness), 0);
                break;
            case 3:
                x = Random.Range(bottomX + margin, topX - margin);
                y = bottomY - margin;
                randomDirection = new Vector3(Random.Range(-steepness, steepness), 1, 0);
                break;
        }
        Vector3 randomPoint = new Vector3(x, y, 0);
        arrow.transform.position = randomPoint;
        arrowBehaviour.targetPosition = arrowAim ? (player.transform.position - randomPoint): randomDirection;
        arrowBehaviour.RestartDirection(); // OnEnable triggers before randomizing values (i think?), so I must put this here to redo that TODO: check that out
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
        laserBehaviour.direction = laserAim ? (player.transform.position - randomizedPoint) : direction;
        warner.direction = laserAim ? (player.transform.position - randomizedPoint) : direction;

        laserBehaviour.waitTime = warner.stayTime;
    }
}
