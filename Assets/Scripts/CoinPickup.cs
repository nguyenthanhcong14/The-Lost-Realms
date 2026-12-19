using FMODUnity;
using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [Header("Giá trị đồng xu")]
    [SerializeField] private int coinValue = 10;

    [Header("Hiệu ứng nảy & hút về phía Player")]
    [SerializeField] private float magnetRange = 2.5f;   // Khoảng cách bắt đầu hút vào PlayerG
    [SerializeField] private float magnetSpeed = 7f;     // Tốc độ bay về phía PlayerG
    [SerializeField] private float popRadius = 0.6f;     // Bán kính văng nhẹ khi vừa rơi ra

    [Header("Âm thanh FMOD")]
    [SerializeField] private EventReference pickupSound;

    private Transform playerTransform;
    private Vector3 targetDropOffset;
    private float spawnTime;
    private bool isCollected = false; // Chặn kích hoạt nhặt nhiều lần từ nhiều collider

    void Start()
    {
        spawnTime = Time.time;

        Player playerObj = FindAnyObjectByType<Player>();
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }

        // Tạo điểm rơi ngẫu nhiên nhẹ xung quanh vị trí quái chết (nhất là khi rơi nhiều xu)
        Vector2 randomCircle = Random.insideUnitCircle * popRadius;
        targetDropOffset = transform.position + new Vector3(randomCircle.x, randomCircle.y, 0f);
    }

    void Update()
    {
        // Trong 0.25s đầu, xu văng nhẹ ra xung quanh vị trí quái vừa chết
        if (Time.time - spawnTime < 0.25f)
        {
            transform.position = Vector3.Lerp(transform.position, targetDropOffset, Time.deltaTime * 10f);
            return;
        }

        // Khi PlayerG lại gần trong tầm magnetRange, xu tự động bay vào người chơi
        if (playerTransform != null)
        {
            float distance = Vector2.Distance(transform.position, playerTransform.position);
            if (distance <= magnetRange)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    playerTransform.position,
                    magnetSpeed * Time.deltaTime
                );
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected) return;

        Player player = collision.GetComponentInParent<Player>();
        if (collision.CompareTag("Player") || player != null)
        {
            isCollected = true;

            if (CoinManager.Instance != null)
            {
                CoinManager.Instance.AddCoins(coinValue);
            }

            if (!pickupSound.IsNull)
            {
                RuntimeManager.PlayOneShot(pickupSound, transform.position);
            }

            Destroy(gameObject);
        }
    }
}