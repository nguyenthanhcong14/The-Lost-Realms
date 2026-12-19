using UnityEngine;

public class EnergyPickup : MonoBehaviour
{
    [Header("Lượng Energy hồi phục")]
    [SerializeField] private float energyAmount = 35f;

    [Header("Hút khi Player lại gần ")]
    [SerializeField] private bool enableMagnet = true;
    [SerializeField] private float magnetRange = 2.5f;
    [SerializeField] private float magnetSpeed = 7f;

    private Transform playerTransform;

    private void Start()
    {
        Player playerObj = FindAnyObjectByType<Player>();
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    private void Update()
    {
        if (!enableMagnet || playerTransform == null) return;

        float distance = Vector2.Distance(transform.position, playerTransform.position);
        if (distance <= magnetRange)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                playerTransform.position,
                magnetSpeed * Time.deltaTime
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponentInParent<Player>();
        if (collision.CompareTag("Player") || player != null)
        {
            if (player == null)
            {
                player = FindAnyObjectByType<Player>();
            }

            if (player != null)
            {
                player.RestoreEnergy(energyAmount);
            }

            Destroy(gameObject);
        }
    }
}