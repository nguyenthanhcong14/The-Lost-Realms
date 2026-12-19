using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("Hiển thị UI")]
    [SerializeField] private TextMeshProUGUI timerText;       // Text đếm giờ trên HUD
    [SerializeField] private TextMeshProUGUI summaryTimerText; // (Tùy chọn) Text hiện tổng thời gian ở Defeat/Win Popup

    [Header("Cấu hình bộ đếm")]
    [SerializeField] private bool countDown = false;          // false = đếm tăng dần, true = đếm ngược
    [SerializeField] private float startSeconds = 0f;         // Nếu countDown = true, nhập số giây (vd: 300 = 5 phút)
    [SerializeField] private bool showHours = false;          // Bật nếu muốn định dạng HH:MM:SS

    private float currentTime;
    private bool isRunning = true;

    public float CurrentTime => currentTime;

    void Start()
    {
        currentTime = countDown ? startSeconds : 0f;
        isRunning = true;
        UpdateTimerUI();
    }

    void Update()
    {
        if (!isRunning) return;

        // Dùng Time.deltaTime để tự động tạm dừng khi PauseManager đặt Time.timeScale = 0
        if (countDown)
        {
            currentTime -= Time.deltaTime;
            if (currentTime <= 0f)
            {
                currentTime = 0f;
                isRunning = false;
                OnTimeUp();
            }
        }
        else
        {
            currentTime += Time.deltaTime;
        }

        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        string formatted = GetFormattedTime();

        if (timerText != null)
            timerText.text = formatted;

        if (summaryTimerText != null)
            summaryTimerText.text = formatted;
    }

    public string GetFormattedTime()
    {
        int totalSeconds = Mathf.FloorToInt(currentTime);
        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;

        if (showHours || hours > 0)
            return $"{hours:00}:{minutes:00}:{seconds:00}";

        return $"{minutes:00}:{seconds:00}";
    }

    // Gọi hàm này khi nhân vật thua (DefeatPopup) hoặc thắng màn chơi
    public void StopTimer()
    {
        isRunning = false;
        UpdateTimerUI();
    }

    public void ResumeTimer()
    {
        isRunning = true;
    }

    public void ResetTimer()
    {
        currentTime = countDown ? startSeconds : 0f;
        isRunning = true;
        UpdateTimerUI();
    }

    private void OnTimeUp()
    {
        // Xử lý khi hết giờ nếu dùng chế độ đếm ngược (ví dụ gọi màn DefeatPopup)
        Debug.Log("Hết thời gian màn chơi!");
    }
}