using UnityEngine;
using UnityEngine.UI;
using FMODUnity;

public class Player : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    [Header("HP")]
    [SerializeField] private float maxHp = 100f;
    private float currentHp;
    [SerializeField] private Image hpBar;

    [Header("Energy (Không tự hồi phục)")]
    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float energyDrainRate = 25f; // Tốc độ tụt Energy mỗi giây khi chạy
    [SerializeField] private Image energyBar;              // Kéo thanh Energy fill (Image Type = Filled) vào đây

    private float currentEnergy;

    [Header("Defeat & Game Over")]
    [SerializeField] private DefeatController defeatController; // Kéo object có gắn DefeatController (vd: HUD_Main)
    [SerializeField] private GameObject defeatPopupFallback;   // Dự phòng nếu chưa dùng DefeatController
    [SerializeField] private bool destroyOnDie = false;

    [Header("FMOD Audio")]
    [SerializeField] private EventReference footstepEvent;
    [SerializeField] private EventReference bushEnterEvent;

    [Header("Footstep Timing")]
    [SerializeField] private float walkStepInterval = 0.45f; // Đi bộ: 0.45s / bước
    [SerializeField] private float runStepInterval = 0.24f;  // Chạy: 0.24s / bước (nhanh hơn)

    private float stepTimer;
    private bool isDead = false;

    public void UpdateFootsteps(bool isMoving, bool isRunning)
    {
        if (!isMoving)
        {
            stepTimer = 0f;
            return;
        }

        stepTimer -= Time.deltaTime;
        if (stepTimer <= 0f)
        {
            PlayFootstep();
            stepTimer = isRunning ? runStepInterval : walkStepInterval;
        }
    }

    public void PlayFootstep()
    {
        if (!footstepEvent.IsNull)
        {
            RuntimeManager.PlayOneShot(footstepEvent, transform.position);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Bush"))
    {
        if (!bushEnterEvent.IsNull)
        {
            RuntimeManager.PlayOneShot(
                bushEnterEvent,
                transform.position
            );
        }
    }
}

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        currentHp = maxHp;
        UpdateHpBar();

        currentEnergy = maxEnergy;
        UpdateEnergyBar();
    }

    void Update()
    {
        if (isDead) return;
        MovePlayer();
    }

    void MovePlayer()
    {
        Vector2 playerInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        bool isMoving = playerInput != Vector2.zero;
        bool wantsToRun = isMoving && Input.GetKey(KeyCode.LeftShift);

        // Chỉ chạy nhanh khi còn Energy; hết Energy sẽ tự về tốc độ đi bộ
        bool isRunning = wantsToRun && currentEnergy > 0f;

        if (isRunning)
        {
            currentEnergy -= energyDrainRate * Time.deltaTime;
            currentEnergy = Mathf.Max(0f, currentEnergy);
            UpdateEnergyBar();
        }

        UpdateFootsteps(isMoving, isRunning);

        float currentSpeed = isRunning ? runSpeed : walkSpeed;
        if (rb != null)
        {
            rb.linearVelocity = playerInput.normalized * currentSpeed;
        }

        if (spriteRenderer != null)
        {
            if (playerInput.x < 0)
            {
                spriteRenderer.flipX = true;
            }
            else if (playerInput.x > 0)
            {
                spriteRenderer.flipX = false;
            }
        }

        if (animator != null)
        {
            animator.SetBool("IsRun", isRunning);
            animator.speed = isMoving ? 1f : 0f;
        }
    }

    public void RestoreEnergy(float amount)
    {
        if (isDead || amount <= 0f) return;

        currentEnergy = Mathf.Min(maxEnergy, currentEnergy + amount);
        UpdateEnergyBar();
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHp -= damage;
        currentHp = Mathf.Max(currentHp, 0);
        UpdateHpBar();
        if (currentHp <= 0)
        {
            Die();
        }
    }

    public void Heal(float healValue)
    {
        if (isDead) return;

        if (currentHp < maxHp)
        {
            currentHp += healValue;
            currentHp = Mathf.Min(currentHp, maxHp);
            UpdateHpBar();
        }
    }
    
    public bool CanHeal()
    {
        return !isDead && currentHp < maxHp;
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        stepTimer = 0f;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        if (animator != null)
        {
            animator.SetBool("IsRun", false);
            animator.speed = 0f;
        }

        DefeatController targetDefeat = defeatController != null
            ? defeatController
            : FindAnyObjectByType<DefeatController>();

        if (targetDefeat != null)
        {
            targetDefeat.TriggerDefeat();
        }
        else
        {
            GameTimer timer = FindAnyObjectByType<GameTimer>();
            if (timer != null)
            {
                timer.StopTimer();
            }

            if (defeatPopupFallback != null)
            {
                defeatPopupFallback.SetActive(true);
            }

            Time.timeScale = 0f;
        }

        if (destroyOnDie)
        {
            Destroy(gameObject);
        }
    }

    private void UpdateHpBar()
    {
        if (hpBar != null)
        {
            hpBar.fillAmount = currentHp / maxHp;
        }
    }

    private void UpdateEnergyBar()
    {
        if (energyBar != null)
        {
            energyBar.fillAmount = currentEnergy / maxEnergy;
        }
    }
}