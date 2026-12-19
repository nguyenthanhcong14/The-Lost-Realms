using UnityEngine;
using UnityEngine.UI;
using TMPro;
using FMODUnity;

public class HealthPotionController : MonoBehaviour
{
    [Header("Tham chiếu Player & Thông số hồi máu")]
    [SerializeField] private Player player;
    [SerializeField] private float healAmount = 40f;         // Lượng máu hồi mỗi bình
    [SerializeField] private int potionCount = 3;            // Số bình máu ban đầu
    [SerializeField] private int maxPotions = 5;             // Giới hạn tối đa bình mang theo
    [SerializeField] private float useCooldown = 0.5f;       // Chống bấm nhầm 2 lần liên tiếp

    [Header("Hiển thị UI trên ô phím 3 (Tùy chọn)")]
    [SerializeField] private Image potionIcon;               // Image bình thuốc đỏ trên HUD
    [SerializeField] private TextMeshProUGUI countText;      // Số lượng bình còn lại (nếu có)

    [Header("Âm thanh FMOD (Tùy chọn)")]
    [SerializeField] private EventReference drinkPotionEvent;

    private float nextUseTime = 0f;

    private void Start()
    {
        if (player == null)
        {
            player = FindAnyObjectByType<Player>();
        }
        UpdatePotionUI();
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        // Bấm phím 3 trên bàn phím (hoặc NumPad 3) để uống thuốc máu
        if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
        {
            UsePotion();
        }
    }

    public void UsePotion()
    {
        if (Time.time < nextUseTime) return;
        if (potionCount <= 0) return;

        if (player == null)
        {
            player = FindAnyObjectByType<Player>();
        }

        // Nếu chưa đầy máu mới cho uống để tránh tốn bình vô ích
        if (player != null && player.CanHeal())
        {
            player.Heal(healAmount);
            potionCount--;
            nextUseTime = Time.time + useCooldown;
            UpdatePotionUI();

            if (!drinkPotionEvent.IsNull)
            {
                RuntimeManager.PlayOneShot(drinkPotionEvent, player.transform.position);
            }
        }
    }

    // Gọi hàm này nếu sau này bạn nhặt thêm bình máu rơi từ quái/rương
    public void AddPotion(int amount = 1)
    {
        if (amount <= 0) return;
        potionCount = Mathf.Clamp(potionCount + amount, 0, maxPotions);
        UpdatePotionUI();
    }

    private void UpdatePotionUI()
    {
        if (countText != null)
        {
            countText.text = potionCount.ToString();
        }

        // Làm mờ icon bình thuốc khi hết bình (potionCount == 0)
        if (potionIcon != null)
        {
            Color c = potionIcon.color;
            c.a = potionCount > 0 ? 1f : 0.35f;
            potionIcon.color = c;
        }
    }
}