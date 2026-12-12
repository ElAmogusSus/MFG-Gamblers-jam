using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class WaveData
{
    public float waveLengthSeconds;
    public bool spawnArrows;
    public float arrowSpawnTime;
    public bool spawnBombs;
    public float bombSpawnTime;
    public bool spawnLasers;
    public float laserSpawnTime;

    public WaveData(float waveLengthSeconds, bool spawnArrows, float arrowSpawnTime, bool spawnBombs, float bombSpawnTime, bool spawnLasers, float laserSpawnTime)
    {
        this.waveLengthSeconds = waveLengthSeconds;
        this.spawnArrows = spawnArrows;
        this.arrowSpawnTime = arrowSpawnTime;
        this.spawnBombs = spawnBombs;
        this.bombSpawnTime = bombSpawnTime;
        this.spawnLasers = spawnLasers;
        this.laserSpawnTime = laserSpawnTime;
    }
}
