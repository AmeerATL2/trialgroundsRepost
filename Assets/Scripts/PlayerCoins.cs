using UnityEngine;
using TMPro;

public class PlayerCoins : MonoBehaviour
{
    public int coins = 0;
    public TMP_Text coinText; // Use TMP_Text for TextMeshPro

    void Start()
    {
        UpdateCoinUI();
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        UpdateCoinUI();
        Debug.Log("Collected coin! Total coins: " + coins);
    }

    void UpdateCoinUI()
    {
        if (coinText != null)
        {
            coinText.text = "Coins: " + coins;
        }
    }
}
