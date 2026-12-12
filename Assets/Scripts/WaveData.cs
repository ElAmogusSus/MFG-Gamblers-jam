using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class WaveData
{
    public float waveLengthSeconds;
    public float arrowSpawnTime;
    public float bombSpawnTime;
    public float laserSpawnTime;

    public WaveData(float waveLengthSeconds, bool spawnArrows, float arrowSpawnTime, bool spawnBombs, float bombSpawnTime, bool spawnLasers, float laserSpawnTime)
    {
        this.waveLengthSeconds = waveLengthSeconds;
        this.arrowSpawnTime = arrowSpawnTime;
        this.bombSpawnTime = bombSpawnTime;
        this.laserSpawnTime = laserSpawnTime;
    }
}
