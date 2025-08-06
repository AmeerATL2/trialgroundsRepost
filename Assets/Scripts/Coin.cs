using UnityEngine;

public class Coin : MonoBehaviour
{
    public int coinValue = 1;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerCoins coins = other.GetComponent<PlayerCoins>();
            if (coins != null)
            {
                coins.AddCoins(coinValue);
            }

            Destroy(gameObject);
        }
    }
}
