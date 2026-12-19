using System;
using UnityEngine;

public class BankCoinManager : MonoBehaviour
{
    public static BankCoinManager Instance { get; private set; }

    private const string BankCoinsKey = "LostRealms_BankCoins";

    public int TotalBankCoins { get; private set; }

    public event Action<int> OnBankCoinsChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadCoins();
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    public void LoadCoins()
    {
        TotalBankCoins = Mathf.Max(0, PlayerPrefs.GetInt(BankCoinsKey, 0));
        OnBankCoinsChanged?.Invoke(TotalBankCoins);
    }

    public void AddToBank(int amount)
    {
        if (amount <= 0) return;

        TotalBankCoins += amount;
        SaveAndNotify();
    }

    public bool TrySpendFromBank(int amount)
    {
        if (amount <= 0) return true;
        if (TotalBankCoins < amount) return false;

        TotalBankCoins -= amount;
        SaveAndNotify();
        return true;
    }

    public void SetBankCoins(int amount)
    {
        TotalBankCoins = Mathf.Max(0, amount);
        SaveAndNotify();
    }

    private void SaveAndNotify()
    {
        PlayerPrefs.SetInt(BankCoinsKey, TotalBankCoins);
        PlayerPrefs.Save();
        OnBankCoinsChanged?.Invoke(TotalBankCoins);
    }
}