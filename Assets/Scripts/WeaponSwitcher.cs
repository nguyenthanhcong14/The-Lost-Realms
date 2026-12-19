using UnityEngine;
using UnityEngine.UI;

public class WeaponSwitcher : MonoBehaviour
{
    [Header("Vũ khí của PlayerG")]
    [SerializeField] private GameObject swordObject; // Kéo object "Kiếm"
    [SerializeField] private GameObject gunObject;   // Kéo object "Súng lục"

    [Header("HUD BottomRight_Group")]
    [SerializeField] private Image swordSlotImage;   // Ô số 1 (Kiếm)
    [SerializeField] private Image gunSlotImage;     // Ô số 2 (Súng)
    [SerializeField] private GameObject ammoPanel;   // Thanh đạn gắn cạnh ô số 2

    [Header("Hiệu ứng trạng thái ô HUD")]
    [SerializeField] private Color activeColor = Color.white;
    [SerializeField] private Color inactiveColor = new Color(0.55f, 0.55f, 0.55f, 0.75f);
    [SerializeField] private float activeScale = 1.08f;
    [SerializeField] private float inactiveScale = 1.0f;

    // 1 = Kiếm, 2 = Súng
    public int CurrentWeapon { get; private set; } = 1;

    private Gun gunScript;

    void Awake()
    {
        if (gunObject != null)
        {
            gunScript = gunObject.GetComponent<Gun>();
        }
    }

    void Start()
    {
        // Mặc định cầm Kiếm (phím 1) khi bắt đầu màn chơi
        SwitchWeapon(1);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        {
            SwitchWeapon(1);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
        {
            SwitchWeapon(2);
        }

        // Hỗ trợ lăn chuột để đổi nhanh qua lại giữa Kiếm và Súng
        float scroll = Input.GetAxisRaw("Mouse ScrollWheel");
        if (scroll > 0f && CurrentWeapon != 1)
        {
            SwitchWeapon(1);
        }
        else if (scroll < 0f && CurrentWeapon != 2)
        {
            SwitchWeapon(2);
        }
    }

    public void SwitchWeapon(int weaponId)
    {
        CurrentWeapon = weaponId;
        bool useSword = (weaponId == 1);

        // Bật/tắt vũ khí trên tay nhân vật
        if (swordObject != null)
        {
            swordObject.SetActive(useSword);
        }

        if (gunObject != null)
        {
            gunObject.SetActive(!useSword);
            if (gunScript != null)
            {
                gunScript.enabled = !useSword;
            }
        }

        // Chỉ hiện thanh đạn khi đang cầm Súng
        if (ammoPanel != null)
        {
            ammoPanel.SetActive(!useSword);
        }

        UpdateSlotVisual(swordSlotImage, useSword);
        UpdateSlotVisual(gunSlotImage, !useSword);
    }

    private void UpdateSlotVisual(Image slot, bool isSelected)
    {
        if (slot == null) return;

        slot.color = isSelected ? activeColor : inactiveColor;
        slot.rectTransform.localScale = Vector3.one * (isSelected ? activeScale : inactiveScale);
    }
}
