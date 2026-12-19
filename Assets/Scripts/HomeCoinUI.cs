using UnityEngine;
using TMPro;

public class HomeCoinUI : MonoBehaviour
{
    [Header("Hiển thị số coin trong kho ở Home")]
    [SerializeField] private TextMeshProUGUI bankCoinText;
    [SerializeField] private string prefix = ""; // Ví dụ để trống hoặc "x "

    [Header("Panel kho coin chi tiết (tùy chọn)")]
    [SerializeField] private GameObject coinWarehousePopup;

    private void OnEnable()
    {
        if (BankCoinManager.Instance != null)
        {
            BankCoinManager.Instance.OnBankCoinsChanged += HandleCoinsChanged;
            RefreshUI(BankCoinManager.Instance.TotalBankCoins);
        }
        else
        {
            RefreshUI(Mathf.Max(0, PlayerPrefs.GetInt("LostRealms_BankCoins", 0)));
        }
    }

    private void OnDisable()
    {
        if (BankCoinManager.Instance != null)
        {
            BankCoinManager.Instance.OnBankCoinsChanged -= HandleCoinsChanged;
        }
    }

    private void HandleCoinsChanged(int newTotal)
    {
        RefreshUI(newTotal);
    }

    public void RefreshUI(int coins)
    {
        if (bankCoinText != null)
        {
            bankCoinText.text = $"{prefix}{coins}";
        }
    }

    public void OpenWarehousePopup()
    {
        if (coinWarehousePopup != null)
        {
            coinWarehousePopup.SetActive(true);
            RefreshUI(BankCoinManager.Instance != null ? BankCoinManager.Instance.TotalBankCoins : 0);
        }
    }

    public void CloseWarehousePopup()
    {
        if (coinWarehousePopup != null)
        {
            coinWarehousePopup.SetActive(false);
        }
    }
}