using Currency;
using ScriptableObjects.Services;
using TMPro;
using UnityEngine;

namespace UI
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class CoinBalanceText : MonoBehaviour
    {
        private TextMeshProUGUI _label;
        private PlayerCoins _coins;

        private void OnEnable()
        {
            _label = GetComponent<TextMeshProUGUI>();
            _coins = PlayerPrefsSaveService.Main.Coins;
            _coins.BalanceChanged += ShowBalance;
            ShowBalance(_coins.Balance);
        }

        private void OnDisable()
        {
            _coins.BalanceChanged -= ShowBalance;
        }

        private void ShowBalance(int balance)
        {
            _label.text = "Coins : " + balance;
        }
    }
}
