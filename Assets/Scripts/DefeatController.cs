using FMODUnity;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class DefeatController : MonoBehaviour
{
    [Header("Popup & UI")]
    [SerializeField] private GameObject defeatPopup; // Kéo object DefeatPopup vào đây
    [SerializeField] private Button retryButton;     // Nút RETRY
    [SerializeField] private Button exitButton;      // Nút EXIT

    [Header("Thống kê trên DefeatPopup")]
    [SerializeField] private TextMeshProUGUI coinEarnedText; // Text hiển thị coin nhận được
    [SerializeField] private TextMeshProUGUI playTimeText;   // Text hiển thị thời gian chơi

    [Header("Cấu hình chuyển cảnh")]
    [SerializeField] private string exitSceneName = "Home"; // Tên Scene khi bấm EXIT
    [SerializeField] private bool pauseOnDefeat = true;

    [Header("Âm thanh FMOD")]
    [SerializeField] private EventReference deathOrDefeatSound;

    private bool isDefeated = false;

    void Awake()
    {
        if (retryButton != null)
        {
            retryButton.onClick.AddListener(RetryLevel);
        }

        if (exitButton != null)
        {
            exitButton.onClick.AddListener(ExitToMenu);
        }
    }

    void Start()
    {
        if (defeatPopup != null)
        {
            defeatPopup.SetActive(false);
        }
    }

    public void TriggerDefeat()
    {
        if (isDefeated) return;
        isDefeated = true;

        PlayDeathOrDefeatSound();

        GameTimer timer = FindAnyObjectByType<GameTimer>();
        if (timer != null)
        {
            timer.StopTimer();
        }

        UpdateDefeatStats(timer);
        int coinsEarned = CoinManager.Instance != null ? CoinManager.Instance.CurrentCoins : 0;
        if (BankCoinManager.Instance != null && coinsEarned > 0)
        {
            BankCoinManager.Instance.AddToBank(coinsEarned);
        }

        if (defeatPopup != null)
        {
            defeatPopup.SetActive(true);
        }

        if (pauseOnDefeat)
        {
            Time.timeScale = 0f;
        }
    }

    private void PlayDeathOrDefeatSound()
    {
        if (!deathOrDefeatSound.IsNull)
        {
            RuntimeManager.PlayOneShot(deathOrDefeatSound, transform.position);
        }
    }

    private void UpdateDefeatStats(GameTimer timer)
    {
        int coinsEarned = CoinManager.Instance != null ? CoinManager.Instance.CurrentCoins : 0;
        if (coinEarnedText != null)
        {
            coinEarnedText.text = coinsEarned.ToString();
        }

        if (playTimeText != null)
        {
            playTimeText.text = timer != null
                ? timer.GetFormattedTime()
                : FormatFallbackTime(Time.timeSinceLevelLoad);
        }
    }

    private string FormatFallbackTime(float totalSeconds)
    {
        int secondsInt = Mathf.Max(0, Mathf.FloorToInt(totalSeconds));
        int minutes = secondsInt / 60;
        int seconds = secondsInt % 60;
        return $"{minutes:00}:{seconds:00}";
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.buildIndex);
    }

    public void ExitToMenu()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(exitSceneName))
        {
            SceneManager.LoadScene(exitSceneName);
        }
    }
}