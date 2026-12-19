using UnityEngine;
using UnityEngine.UI;

public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected float enemyMoveSpeed = 1f;
    protected Player player;
    [SerializeField] protected float maxHp = 50f;
    protected float currentHp;
    [SerializeField] private Image hpBar;
    [SerializeField] protected float enterDamage = 10f;
    [SerializeField] protected float stayDamage = 1f;

    [Header("Rơi vật phẩm khi chết (Coin)")]
    [SerializeField] private GameObject coinPrefab;      // Kéo Prefab Coin vào đây
    [SerializeField] private int minCoinDrop = 1;        // Số xu rơi tối thiểu
    [SerializeField] private int maxCoinDrop = 3;        // Số xu rơi tối đa
    [Range(0f, 1f)]
    [SerializeField] private float dropChance = 1f;      // 1 = 100% rơi

    private bool isDead = false;
    protected bool hasScaledDifficulty = false;

    public virtual void ApplyDifficultyScaling(float hpMultiplier, float speedMultiplier, float damageMultiplier)
    {
        if (hasScaledDifficulty) return;
        hasScaledDifficulty = true;

        maxHp *= hpMultiplier;
        enemyMoveSpeed *= speedMultiplier;
        enterDamage *= damageMultiplier;
        stayDamage *= damageMultiplier;
    }

    protected virtual void Start()
    {
        player = FindAnyObjectByType<Player>();
        currentHp = maxHp;
        UpdateHpBar();
    }

    protected virtual void Update()
    {
        MoveToPlayer();
    }

    protected void MoveToPlayer()
    {
        if (player != null)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                player.transform.position,
                enemyMoveSpeed * Time.deltaTime
            );
            FlipEnemy();
        }
    }

    protected void FlipEnemy()
    {
        if (player != null)
        {
            transform.localScale = new Vector3(
                player.transform.position.x < transform.position.x ? -1 : 1,
                1,
                1
            );
        }
    }

    public virtual void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHp -= damage;
        currentHp = Mathf.Max(currentHp, 0);  // neu hp duoi 0 thi tra ve 0
        UpdateHpBar();
        if (currentHp <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        if (isDead) return;
        isDead = true;

        if (BossSpawnController.Instance != null)
        {
            BossSpawnController.Instance.RegisterEnemyKilled(this);
        }

        

        DropCoins();
        Destroy(gameObject);
    }

    protected void DropCoins()
    {
        if (coinPrefab == null) return;
        if (Random.value > dropChance) return;

        int dropCount = Random.Range(minCoinDrop, maxCoinDrop + 1);
        for (int i = 0; i < dropCount; i++)
        {
            Instantiate(coinPrefab, transform.position, Quaternion.identity);
        }
    }

    protected void UpdateHpBar()
    {
        if (hpBar != null)
        {
            hpBar.fillAmount = currentHp / maxHp;
        }
    }
}