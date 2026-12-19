using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossSpawnController : MonoBehaviour
{
    public static BossSpawnController Instance { get; private set; }

    [Header("Cấu hình Boss Endless")]
    [SerializeField] private GameObject bossObjectInScene;
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private Transform bossSpawnPoint;

    [Header("Đường cong sức mạnh Boss (Tăng nhanh đầu, dịu dần về sau)")]
    [SerializeField] private float bossHpScalePerWave = 0.35f;     // Hệ số căn bậc hai cho Máu Boss
    [SerializeField] private float maxBossHpMultiplier = 5.0f;     // Trần tối đa 5x máu Boss gốc

    [SerializeField] private float bossSpeedScalePerWave = 0.06f;  // Hệ số căn bậc hai cho Tốc độ Boss
    [SerializeField] private float maxBossSpeedMultiplier = 1.45f; // Trần tối đa 1.45x tốc độ Boss

    [SerializeField] private float bossDamageScalePerWave = 0.20f; // Hệ số căn bậc hai cho Sát thương Boss
    [SerializeField] private float maxBossDamageMultiplier = 2.4f; // Trần tối đa 2.4x sát thương Boss

    [Header("Thanh quá trình trên HUD")]
    [SerializeField] private Image progressBarFill;
    [SerializeField] private TextMeshProUGUI killProgressText;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private string bossPhaseLabel = "BOSS!";

    public int CurrentWave { get; private set; } = 1;
    public int KilledInCurrentWave { get; private set; } = 0;

    private bool bossSpawnedThisWave = false;
    private Enemy activeBoss;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (bossObjectInScene != null)
        {
            bossObjectInScene.SetActive(false);
        }
    }

    private void Start()
    {
        UpdateProgressUI();
    }

    public void RegisterEnemyKilled(Enemy deadEnemy)
    {
        if (deadEnemy == null) return;

        if (deadEnemy is BossEnemy)
        {
            if (bossSpawnedThisWave)
            {
                AdvanceToNextWave();
            }
            return;
        }

        if (bossSpawnedThisWave) return;

        KilledInCurrentWave++;
        UpdateProgressUI();

        int targetCount = EnemySpawner.Instance != null
            ? EnemySpawner.Instance.TargetEnemiesThisWave
            : 20;

        bool spawnerDone = EnemySpawner.Instance == null || EnemySpawner.Instance.FinishedSpawningThisWave;

        if (spawnerDone && KilledInCurrentWave >= targetCount)
        {
            SpawnBossForCurrentWave();
        }
    }

    private void SpawnBossForCurrentWave()
    {
        if (bossSpawnedThisWave) return;
        bossSpawnedThisWave = true;

        UpdateProgressUI();

        Vector3 spawnPos = bossSpawnPoint != null
            ? bossSpawnPoint.position
            : (bossObjectInScene != null ? bossObjectInScene.transform.position : transform.position);

        int waveOffset = Mathf.Max(0, CurrentWave - 1);
        float curveFactor = Mathf.Sqrt(waveOffset);
        float hpMult = Mathf.Min(maxBossHpMultiplier, 1f + bossHpScalePerWave * curveFactor);
        float spdMult = Mathf.Min(maxBossSpeedMultiplier, 1f + bossSpeedScalePerWave * curveFactor);
        float dmgMult = Mathf.Min(maxBossDamageMultiplier, 1f + bossDamageScalePerWave * curveFactor);

        if (bossPrefab != null)
        {
            GameObject bossObj = Instantiate(bossPrefab, spawnPos, Quaternion.identity);
            activeBoss = bossObj.GetComponent<Enemy>();
            if (activeBoss != null)
            {
                activeBoss.ApplyDifficultyScaling(hpMult, spdMult, dmgMult);
            }
        }
        else if (bossObjectInScene != null)
        {
            bossObjectInScene.transform.position = spawnPos;
            activeBoss = bossObjectInScene.GetComponent<Enemy>();
            if (activeBoss != null)
            {
                activeBoss.ApplyDifficultyScaling(hpMult, spdMult, dmgMult);
            }
            bossObjectInScene.SetActive(true);
        }
    }

    private void AdvanceToNextWave()
    {
        CurrentWave++;
        KilledInCurrentWave = 0;
        bossSpawnedThisWave = false;
        activeBoss = null;

        if (EnemySpawner.Instance != null)
        {
            EnemySpawner.Instance.StartWave(CurrentWave);
        }

        UpdateProgressUI();
    }

    private void UpdateProgressUI()
    {
        int targetCount = EnemySpawner.Instance != null
            ? EnemySpawner.Instance.TargetEnemiesThisWave
            : 20;

        int clampedKills = Mathf.Min(KilledInCurrentWave, targetCount);
        float ratio = targetCount > 0 ? (float)clampedKills / targetCount : 1f;

        if (progressBarFill != null)
        {
            progressBarFill.fillAmount = ratio;
        }

        if (killProgressText != null)
        {
            killProgressText.text = bossSpawnedThisWave
                ? bossPhaseLabel
                : $"{clampedKills} / {targetCount}";
        }

        if (waveText != null)
        {
            waveText.text = $"Wave {CurrentWave}";
        }
    }
}