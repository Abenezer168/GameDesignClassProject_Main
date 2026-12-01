using UnityEngine;

public class CoinGate : MonoBehaviour
{
    public int requiredCoins = 60;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            int coins = GameManager.instance.coinCount;

            if (coins >= requiredCoins)
            {
                gameObject.SetActive(false);
            }
            else
            {
                GameManager.instance.GameOver("Not enough coins!");
            }
        }
    }
}