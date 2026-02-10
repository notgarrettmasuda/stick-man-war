using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("Wave Settings")]
    public float waveDurationSeconds = 20f;
    public float breakBetweenWavesSeconds = 5f;

    [Tooltip("How often an enemy unit spawns during an active wave.")]
    public float enemySpawnInterval = 2f;

    [Header("Enemy Units (pick a few UnitStats)")]
    public UnitStats[] enemyUnitPool;

    [Header("References")]
    public Transform enemySpawnPoint;
    public UnitSpawner spawner;
    public GameManager gameManager;

    private float _waveTimer;
    private float _breakTimer;
    private float _spawnTimer;

    private bool _waveActive = true;

    private void Start()
    {
        _waveTimer = waveDurationSeconds;
        _breakTimer = breakBetweenWavesSeconds;
        _spawnTimer = 0f;
        _waveActive = true;
    }

    private void Update()
    {
        if (gameManager != null && gameManager.IsEnded) return;
        if (enemyUnitPool == null || enemyUnitPool.Length == 0) return;

        if (_waveActive)
        {
            _waveTimer -= Time.deltaTime;
            _spawnTimer -= Time.deltaTime;

            if (_spawnTimer <= 0f)
            {
                _spawnTimer = enemySpawnInterval;
                SpawnEnemy();
            }

            if (_waveTimer <= 0f)
            {
                _waveActive = false;
                _breakTimer = breakBetweenWavesSeconds;
            }
        }
        else
        {
            _breakTimer -= Time.deltaTime;
            if (_breakTimer <= 0f)
            {
                _waveActive = true;
                _waveTimer = waveDurationSeconds;
            }
        }
    }

    private void SpawnEnemy()
    {
        if (spawner == null || enemySpawnPoint == null) return;

        UnitStats pick = enemyUnitPool[Random.Range(0, enemyUnitPool.Length)];
        spawner.Spawn(pick, enemySpawnPoint.position, isUserTeam: false);
    }
}
