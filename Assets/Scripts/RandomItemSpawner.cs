using System.Collections.Generic;
using UnityEngine;

public class RandomItemSpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnableItem
    {
        public string itemName;
        public GameObject prefab;
        [Range(0.1f, 100f)]
        public float weight = 1f; // Tỉ lệ xuất hiện tương đối (vd: Đạn = 2, Thuốc máu = 1)
    }

    [Header("Danh sách vật phẩm (Thuốc máu, Đạn...)")]
    [SerializeField] private List<SpawnableItem> items = new List<SpawnableItem>();

    [Header("Thời gian xuất hiện")]
    [SerializeField] private float minSpawnInterval = 8f;    // Khoảng nghỉ ngắn nhất (giây)
    [SerializeField] private float maxSpawnInterval = 15f;   // Khoảng nghỉ dài nhất (giây)
    [SerializeField] private int maxActiveItemsOnMap = 8;   // Giới hạn số item tồn tại cùng lúc trên sân
    [SerializeField] private float itemLifetime = 25f;       // Tự biến mất sau N giây nếu không nhặt (0 = vĩnh viễn)

    [Header("Vùng sinh ngẫu nhiên (2D)")]
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-12f, -8f); // Góc dưới-trái
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(12f, 8f);   // Góc trên-phải
    [SerializeField] private LayerMask obstacleMask;                          // Layer tường / vật cản (nếu có)
    [SerializeField] private float obstacleCheckRadius = 0.4f;
    [SerializeField] private int maxPositionAttempts = 12;

    [Header("Thông báo HUD khi có vật phẩm")]
    [SerializeField] private GameObject alertObject;          // Kéo ItemAlertIcon (!) trên HUD_Main vào đây
    [SerializeField] private float alertDuration = 5f;        // Thời gian hiển thị dấu chấm than (giây)

    private readonly List<GameObject> spawnedItems = new List<GameObject>();
    private float timer;
    private float alertTimer;

    private void Start()
    {
        if (alertObject != null)
        {
            alertObject.SetActive(false);
        }

        timer = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        UpdateAlertTimer();

        // Dọn các item đã bị nhặt hoặc hết hạn
        spawnedItems.RemoveAll(item => item == null);

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            TrySpawnRandomItem();
            timer = Random.Range(minSpawnInterval, maxSpawnInterval);
        }
    }

    private void UpdateAlertTimer()
    {
        if (alertTimer <= 0f) return;

        alertTimer -= Time.deltaTime;
        if (alertTimer <= 0f)
        {
            alertTimer = 0f;
            if (alertObject != null)
            {
                alertObject.SetActive(false);
            }
        }
    }

    private void TriggerItemAlert()
    {
        if (alertObject == null) return;

        alertObject.SetActive(true);
        alertTimer = alertDuration;
    }

    private void TrySpawnRandomItem()
    {
        if (items == null || items.Count == 0) return;
        if (spawnedItems.Count >= maxActiveItemsOnMap) return;

        GameObject chosenPrefab = PickWeightedRandomPrefab();
        if (chosenPrefab == null) return;

        if (TryGetValidPosition(out Vector3 spawnPos))
        {
            GameObject spawned = Instantiate(chosenPrefab, spawnPos, Quaternion.identity);
            spawnedItems.Add(spawned);
            TriggerItemAlert();

            if (itemLifetime > 0f)
            {
                Destroy(spawned, itemLifetime);
            }
        }
    }

    private GameObject PickWeightedRandomPrefab()
    {
        float totalWeight = 0f;
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] != null && items[i].prefab != null && items[i].weight > 0f)
            {
                totalWeight += items[i].weight;
            }
        }

        if (totalWeight <= 0f) return null;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] == null || items[i].prefab == null || items[i].weight <= 0f) continue;

            cumulative += items[i].weight;
            if (roll <= cumulative)
            {
                return items[i].prefab;
            }
        }

        return null;
    }

    private bool TryGetValidPosition(out Vector3 resultPos)
    {
        for (int i = 0; i < maxPositionAttempts; i++)
        {
            float x = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
            float y = Random.Range(spawnAreaMin.y, spawnAreaMax.y);
            Vector2 candidate = new Vector2(x, y);

            bool blocked = obstacleMask.value != 0 &&
                           Physics2D.OverlapCircle(candidate, obstacleCheckRadius, obstacleMask) != null;

            if (!blocked)
            {
                resultPos = new Vector3(x, y, 0f);
                return true;
            }
        }

        resultPos = Vector3.zero;
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.9f, 0.4f, 0.85f);
        Vector3 center = new Vector3(
            (spawnAreaMin.x + spawnAreaMax.x) * 0.5f,
            (spawnAreaMin.y + spawnAreaMax.y) * 0.5f,
            0f
        );
        Vector3 size = new Vector3(
            Mathf.Abs(spawnAreaMax.x - spawnAreaMin.x),
            Mathf.Abs(spawnAreaMax.y - spawnAreaMin.y),
            0.1f
        );
        Gizmos.DrawWireCube(center, size);
    }
}