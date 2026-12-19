using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance { get; private set; }

    [Header("Hiển thị UI")]
    [SerializeField] private TextMeshProUGUI hudCoinText;

    public int CurrentCoins { get; private set; } = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateCoinUI();
    }

    public void AddCoins(int amount)
    {
        CurrentCoins += amount;
        UpdateCoinUI();
    }

    private void UpdateCoinUI()
    {
        if (hudCoinText != null)
        {
            hudCoinText.text = CurrentCoins.ToString();
        }
    }
}