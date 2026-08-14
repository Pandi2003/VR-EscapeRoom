using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour {
    public static CoinManager instance;
    public TextMeshProUGUI coinText;
    private int totalCoins = 0;

    void Awake() {
        // Asegura que solo haya una instancia
        if (instance == null) {
            instance = this;
        } else {
            Destroy(gameObject);
        }
    }

    public void AddCoin(int amount) {
        totalCoins += amount;
        UpdateCoinUI();
        if (MetricsManager.Instance != null) MetricsManager.Instance.AddCoin();
    }

    void UpdateCoinUI() {
        if (coinText != null)
            coinText.text = "Coins: " + totalCoins.ToString();
    }

    public int GetCoinCount() {
        return totalCoins;
    }
}