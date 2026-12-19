using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [SerializeField] private int ammoAmount = 30;
    [SerializeField] private float magnetRange = 2.2f;
    [SerializeField] private float magnetSpeed = 6.5f;

    private Transform playerTransform;

    private void Start()
    {
        Player player = FindAnyObjectByType<Player>();
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    private void Update()
    {
        if (playerTransform == null) return;

        float dist = Vector2.Distance(transform.position, playerTransform.position);
        if (dist <= magnetRange)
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
        if (!collision.CompareTag("Player") && player == null) return;

        // Tìm Gun (kể cả khi Gun đang bị tắt do đang cầm Kiếm)
        Gun gun = FindAnyObjectByType<Gun>(FindObjectsInactive.Include);
        if (gun != null)
        {
            gun.AddAmmo(ammoAmount);
        }

        Destroy(gameObject);
    }
}