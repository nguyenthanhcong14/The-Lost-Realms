using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance { get; private set; }

    [Header("Cấu hình sinh Enemy theo vòng Endless")]
    [SerializeField] private GameObject[] enemies;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float timeBetweenSpawns = 2f;
    [SerializeField] private float minSpawnInterval = 1.0f;
    [SerializeField] private float spawnDelayReductionPerWave = 0.04f; // Giảm chậm mỗi vòng

    [SerializeField] private int baseEnemiesPerWave = 10;
    [SerializeField] private int enemiesIncreasePerWave = 2;         // Tăng chậm +2 con mỗi vòng

    [Header("Đường cong tăng độ khó (Tăng nhanh đầu, dịu dần về sau)")]
    [SerializeField] private float hpScalePerWave = 0.25f;           // Hệ số căn bậc hai cho Máu
    [SerializeField] private float maxHpMultiplier = 4.0f;           // Trần tối đa 4x máu gốc

    [SerializeField] private float speedScalePerWave = 0.06f;        // Hệ số căn bậc hai cho Tốc độ
    [SerializeField] private float maxSpeedMultiplier = 1.45f;       // Trần tối đa 1.45x tốc độ gốc

    [SerializeField] private float damageScalePerWave = 0.15f;       // Hệ số căn bậc hai cho Sát thương
    [SerializeField] private float maxDamageMultiplier = 2.2f;       // Trần tối đa 2.2x sát thương gốc

    public int CurrentWave { get; private set; } = 1;
    public int TargetEnemiesThisWave { get; private set; }
    public int SpawnedCountThisWave { get; private set; } = 0;
    public bool FinishedSpawningThisWave => SpawnedCountThisWave >= TargetEnemiesThisWave;

    private Coroutine spawnRoutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        TargetEnemiesThisWave = baseEnemiesPerWave;
    }

    private void Start()
    {
        StartWave(1);
    }

    public void StartWave(int waveNumber)
    {
        CurrentWave = Mathf.Max(1, waveNumber);
        TargetEnemiesThisWave = baseEnemiesPerWave + (CurrentWave - 1) * enemiesIncreasePerWave;
        SpawnedCountThisWave = 0;

        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
        }
        spawnRoutine = StartCoroutine(SpawnWaveCoroutine());
    }

    private IEnumerator SpawnWaveCoroutine()
    {
        float currentDelay = Mathf.Max(
            minSpawnInterval,
            timeBetweenSpawns - (CurrentWave - 1) * spawnDelayReductionPerWave
        );

        int waveOffset = Mathf.Max(0, CurrentWave - 1);
        float curveFactor = Mathf.Sqrt(waveOffset);
        float hpMult = Mathf.Min(maxHpMultiplier, 1f + hpScalePerWave * curveFactor);
        float spdMult = Mathf.Min(maxSpeedMultiplier, 1f + speedScalePerWave * curveFactor);
        float dmgMult = Mathf.Min(maxDamageMultiplier, 1f + damageScalePerWave * curveFactor);

        while (SpawnedCountThisWave < TargetEnemiesThisWave)
        {
            yield return new WaitForSeconds(currentDelay);

            if (enemies == null || enemies.Length == 0) continue;
            if (spawnPoints == null || spawnPoints.Length == 0) continue;

            GameObject enemyPrefab = enemies[Random.Range(0, enemies.Length)];
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

            if (enemyPrefab != null && spawnPoint != null)
            {
                GameObject spawnedObj = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
                Enemy enemyComp = spawnedObj.GetComponent<Enemy>();
                if (enemyComp != null)
                {
                    enemyComp.ApplyDifficultyScaling(hpMult, spdMult, dmgMult);
                }

                SpawnedCountThisWave++;
            }
        }
    }
}