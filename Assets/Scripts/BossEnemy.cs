using System.Collections.Generic;
using UnityEngine;

public class BossEnemy : Enemy
{
    private enum BossSkill
    {
        BanDanThuong,
        BanDanVongTron,
        HoiMau,
        SinhMiniEnemy,
        DichChuyen
    }

    private struct PositionSample
    {
        public Vector3 position;
        public float timestamp;

        public PositionSample(Vector3 pos, float time)
        {
            position = pos;
            timestamp = time;
        }
    }

    [Header("Tấn công & Kỹ năng")]
    [SerializeField] private GameObject bulletPrefabs;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float speedDanThuong = 20f;
    [SerializeField] private float speedDanVongTron = 10f;
    [SerializeField] private float hpValue = 100f;
    [SerializeField] private GameObject miniEnemy;
    [SerializeField] private int maxActiveMiniEnemies = 4;

    [Header("Dịch chuyển tới vị trí cũ của Player")]
    [SerializeField] private float rewindSeconds = 1f;

    [Header("Chu kỳ Random Skill")]
    [SerializeField] private float skillCooldown = 3f;         // Thời gian nghỉ giữa mỗi lần dùng skill
    [SerializeField] private float initialSkillDelay = 1.5f;   // Độ trễ lần tung chiêu đầu tiên
    [SerializeField] private float detectionRange = 18f;       // Khoảng cách phát hiện Player để bắt đầu đánh
    [SerializeField] private bool avoidRepeatingSameSkill = true;

    private readonly Queue<PositionSample> playerPositionHistory = new Queue<PositionSample>();
    private readonly List<GameObject> spawnedMiniEnemies = new List<GameObject>();
    private float nextSkillTime;
    private BossSkill? lastUsedSkill = null;

    protected override void Start()
    {
        base.Start();
        nextSkillTime = Time.time + initialSkillDelay;
    }

    protected override void Update()
    {
        base.Update();
        RecordPlayerPosition();

        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);
        if (distanceToPlayer <= detectionRange && Time.time >= nextSkillTime)
        {
            UseRandomSkill();
            nextSkillTime = Time.time + skillCooldown;
        }
    }

    private void UseRandomSkill()
    {
        List<BossSkill> availableSkills = new List<BossSkill>();

        if (bulletPrefabs != null)
        {
            if (firePoint != null) availableSkills.Add(BossSkill.BanDanThuong);
            availableSkills.Add(BossSkill.BanDanVongTron);
        }

        // Chỉ đưa Hồi máu vào danh sách nếu Boss đang mất máu
        if (currentHp < maxHp)
        {
            availableSkills.Add(BossSkill.HoiMau);
        }

        // Chỉ triệu hồi thêm khi chưa vượt quá số lượng lính tối đa trên sân
        spawnedMiniEnemies.RemoveAll(enemy => enemy == null);
        if (miniEnemy != null && spawnedMiniEnemies.Count < maxActiveMiniEnemies)
        {
            availableSkills.Add(BossSkill.SinhMiniEnemy);
        }

        availableSkills.Add(BossSkill.DichChuyen);

        if (availableSkills.Count == 0) return;

        // Tránh lặp lại đúng kỹ năng vừa dùng ngay trước đó (nếu còn chiêu khác để chọn)
        if (avoidRepeatingSameSkill && lastUsedSkill.HasValue && availableSkills.Count > 1)
        {
            availableSkills.Remove(lastUsedSkill.Value);
        }

        BossSkill chosenSkill = availableSkills[Random.Range(0, availableSkills.Count)];
        lastUsedSkill = chosenSkill;

        switch (chosenSkill)
        {
            case BossSkill.BanDanThuong:
                BanDanThuong();
                break;
            case BossSkill.BanDanVongTron:
                BanDanVongTron();
                break;
            case BossSkill.HoiMau:
                HoiMau(hpValue);
                break;
            case BossSkill.SinhMiniEnemy:
                SinhMiniEnemy();
                break;
            case BossSkill.DichChuyen:
                DichChuyen();
                break;
        }
    }

    private void RecordPlayerPosition()
    {
        if (player == null) return;

        playerPositionHistory.Enqueue(new PositionSample(player.transform.position, Time.time));

        while (playerPositionHistory.Count > 1 &&
               Time.time - playerPositionHistory.Peek().timestamp > rewindSeconds + 0.5f)
        {
            playerPositionHistory.Dequeue();
        }
    }

    private Vector3 GetPlayerPositionSecondsAgo(float secondsAgo)
    {
        if (playerPositionHistory.Count == 0)
        {
            return player != null ? player.transform.position : transform.position;
        }

        float targetTime = Time.time - secondsAgo;
        Vector3 chosenPos = playerPositionHistory.Peek().position;

        foreach (PositionSample sample in playerPositionHistory)
        {
            chosenPos = sample.position;
            if (sample.timestamp >= targetTime)
            {
                break;
            }
        }

        return chosenPos;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (player != null)
            {
                player.TakeDamage(enterDamage);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (player != null)
            {
                player.TakeDamage(stayDamage);
            }
        }
    }

    private void BanDanThuong()
    {
        if (player == null || bulletPrefabs == null || firePoint == null) return;

        Vector3 directionToPlayer = player.transform.position - firePoint.position;
        directionToPlayer.Normalize();

        GameObject bullet = Instantiate(bulletPrefabs, firePoint.position, Quaternion.identity);
        EnemyBullet enemyBullet = bullet.GetComponent<EnemyBullet>();
        if (enemyBullet == null)
        {
            enemyBullet = bullet.AddComponent<EnemyBullet>();
        }

        enemyBullet.SetMovementDirection(directionToPlayer * speedDanThuong);
    }

    private void BanDanVongTron()
    {
        if (bulletPrefabs == null) return;

        const int bulletCount = 12;
        float angleStep = 360f / bulletCount;
        for (int i = 0; i < bulletCount; i++)
        {
            float angle = i * angleStep;
            Vector3 bulletDirection = new Vector3(
                Mathf.Cos(Mathf.Deg2Rad * angle),
                Mathf.Sin(Mathf.Deg2Rad * angle),
                0f
            );

            GameObject bullet = Instantiate(bulletPrefabs, transform.position, Quaternion.identity);
            EnemyBullet enemyBullet = bullet.GetComponent<EnemyBullet>();
            if (enemyBullet == null)
            {
                enemyBullet = bullet.AddComponent<EnemyBullet>();
            }

            enemyBullet.SetMovementDirection(bulletDirection * speedDanVongTron);
        }
    }

    private void HoiMau(float hpAmount)
    {
        currentHp = Mathf.Min(currentHp + hpAmount, maxHp);
        UpdateHpBar();
    }

    private void SinhMiniEnemy()
    {
        if (miniEnemy == null) return;
        GameObject spawned = Instantiate(miniEnemy, transform.position, Quaternion.identity);
        spawnedMiniEnemies.Add(spawned);
    }

    private void DichChuyen()
    {
        if (player == null) return;
        transform.position = GetPlayerPositionSecondsAgo(rewindSeconds);
    }

    protected override void Die()
    {
        

        base.Die();
    }
}