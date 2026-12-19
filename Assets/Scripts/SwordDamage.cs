using System.Collections.Generic;
using UnityEngine;

public class SwordDamage : MonoBehaviour
{
    [Header("Thông số sát thương")]
    [SerializeField] private float damage = 25f;
    [SerializeField] private float attackCooldown = 0.35f;   // Thời gian giãn cách giữa 2 cú chém
    [SerializeField] private float hitResetCooldown = 0.45f; // Sau bao lâu cho phép chém lại cùng 1 mục tiêu

    [Header("Tùy chọn va chạm")]
    [SerializeField] private bool onlyDamageWhileAttacking = false;
    [SerializeField] private string enemyTag = "Enemy";

    private float nextAttackTime = 0f;
    private float nextHitResetTime = 0f;
    private bool isAttacking = false;
    private readonly HashSet<EntityId> hitTargetsInCurrentSwing = new HashSet<EntityId>();

    void Update()
    {
        // Tự động xóa danh sách mục tiêu đã trúng đòn theo chu kỳ để lần chém sau luôn tính sát thương
        if (hitTargetsInCurrentSwing.Count > 0 && Time.time >= nextHitResetTime)
        {
            hitTargetsInCurrentSwing.Clear();
        }

        if (onlyDamageWhileAttacking && Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime)
        {
            StartSwing();
        }
    }

    public void StartSwing()
    {
        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;
        nextHitResetTime = Time.time + hitResetCooldown;
        hitTargetsInCurrentSwing.Clear();
    }

    public void EndSwing()
    {
        isAttacking = false;
        hitTargetsInCurrentSwing.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDealDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (isAttacking || !onlyDamageWhileAttacking)
        {
            TryDealDamage(other);
        }
    }

    private void TryDealDamage(Collider2D other)
    {
        if (onlyDamageWhileAttacking && !isAttacking)
            return;

        Enemy enemy = other.GetComponentInParent<Enemy>();
        bool tagMatches = string.IsNullOrEmpty(enemyTag)
            || other.CompareTag(enemyTag)
            || (enemy != null && enemy.CompareTag(enemyTag));

        if (!tagMatches || enemy == null)
            return;

        EntityId targetId = enemy.gameObject.GetEntityId();
        if (hitTargetsInCurrentSwing.Contains(targetId))
            return;

        enemy.TakeDamage(damage);
        hitTargetsInCurrentSwing.Add(targetId);

        // Đảm bảo luôn có bộ đếm reset kể cả khi không gọi StartSwing()
        if (Time.time >= nextHitResetTime)
        {
            nextHitResetTime = Time.time + hitResetCooldown;
        }
    }
}