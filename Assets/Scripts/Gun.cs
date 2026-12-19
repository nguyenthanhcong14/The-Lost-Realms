using UnityEngine;
using TMPro;
using FMODUnity;

public class Gun : MonoBehaviour
{
    [Header("Thông số băng đạn & Kho đạn (Tối đa 500 viên)")]
    [SerializeField] private int maxClipAmmo = 24;        // Số đạn tối đa trong 1 băng
    [SerializeField] private int maxReserveAmmo = 500;    // Giới hạn tối đa đạn dự trữ đem theo
    [SerializeField] private int startingReserveAmmo = 500; // Số đạn dự trữ lúc bắt đầu màn

    private int currentAmmo;
    private int reserveAmmo;

    [Header("Hiển thị UI")]
    [SerializeField] private TextMeshProUGUI ammoText;    // Text hiển thị trên HUD (vd: 24 / 500)

    [Header("Bắn & Xoay súng")]
    [SerializeField] private Transform firePos;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float shotDelay = 0.15f;
    [SerializeField] private EventReference shootEvent;
    [SerializeField] private EventReference reloadEvent;

    private float nextShotTime;
    private Vector3 baseScale;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void Start()
    {
        currentAmmo = maxClipAmmo;
        reserveAmmo = Mathf.Clamp(startingReserveAmmo, 0, maxReserveAmmo);
        UpdateAmmoUI();
    }

    private void Update()
    {
        RotateGun();
        HandleShoot();
        HandleReload();
    }

    private void RotateGun()
    {
        if (Input.mousePosition.x < 0 || Input.mousePosition.x > Screen.width ||
            Input.mousePosition.y < 0 || Input.mousePosition.y > Screen.height)
        {
            return;
        }

        Vector3 displacement = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        float angle = Mathf.Atan2(displacement.y, displacement.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle + 180f);

        if (angle < -90f || angle > 90f)
        {
            transform.localScale = new Vector3(baseScale.x, baseScale.y, baseScale.z);
        }
        else
        {
            transform.localScale = new Vector3(baseScale.x, -baseScale.y, baseScale.z);
        }
    }

    private void HandleShoot()
    {
        if (Input.GetMouseButton(0) && currentAmmo > 0 && Time.time >= nextShotTime)
        {
            nextShotTime = Time.time + shotDelay;
            currentAmmo--;
            UpdateAmmoUI();

            if (bulletPrefab != null && firePos != null)
            {
                Instantiate(bulletPrefab, firePos.position, firePos.rotation);
            }

            if (!shootEvent.IsNull)
            {
                RuntimeManager.PlayOneShot(shootEvent, transform.position);
            }
        }
    }

    private void HandleReload()
    {
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.R))
        {
            Reload();
        }
    }

    public void Reload()
    {
        // Đã đầy băng hoặc hết sạch đạn dự trữ thì không nạp nữa
        if (currentAmmo >= maxClipAmmo || reserveAmmo <= 0) return;

        int ammoNeeded = maxClipAmmo - currentAmmo;
        int ammoToLoad = Mathf.Min(ammoNeeded, reserveAmmo);

        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;
        UpdateAmmoUI();

        if (!reloadEvent.IsNull)
        {
            RuntimeManager.PlayOneShot(reloadEvent, transform.position);
        }
    }

    // Gọi hàm này khi nhặt hộp đạn rơi ra — tự động khóa trần ở mức 500 viên
    public void AddAmmo(int amount)
    {
        if (amount <= 0) return;
        reserveAmmo = Mathf.Clamp(reserveAmmo + amount, 0, maxReserveAmmo);
        UpdateAmmoUI();
    }

    private void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = $"{currentAmmo} / {reserveAmmo}";
        }
    }
}