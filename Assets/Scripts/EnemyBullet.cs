using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    private Vector3 movementDirection;

    void Start()
    {
        Destroy(gameObject, 5f);
    }

    void Update()
    {
        if (movementDirection == Vector3.zero) return;
        transform.position += movementDirection * Time.deltaTime;
    }

    public void SetMovementDirection(Vector3 direction)
    {
        movementDirection = direction;
    }

    public void MultiplyDamage(float multiplier)
    {
        damage = Mathf.Max(0f, damage * multiplier);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Player playerComp = other.GetComponent<Player>();
            if (playerComp != null)
            {
                playerComp.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}