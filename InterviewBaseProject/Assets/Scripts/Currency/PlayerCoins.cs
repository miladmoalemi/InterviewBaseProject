using System;
using Enums;
using ScriptableObjects.Services;

namespace Currency
{
    public sealed class PlayerCoins
    {
        private const string BalanceKey = "PlayerCoins";
        private readonly PlayerPrefsSaveService _save;
        private readonly ICurrency _coins;

        public event Action<int> BalanceChanged;
        public int Balance => _coins.GetBalance();

        public PlayerCoins(PlayerPrefsSaveService save)
        {
            _save = save;
            _coins = CurrencyFactory.Create(CurrencyType.Coin, Math.Max(0, save.LoadInt(BalanceKey)));
        }

        internal bool TryPurchase(int price, string inventoryKey, int quantity)
        {
            if (!_coins.Spend(price))
                return false;

            _save.SaveInts(BalanceKey, Balance, inventoryKey, quantity);
            BalanceChanged?.Invoke(Balance);
            return true;
        }

        public int GrantReward(long amount)
        {
            if (amount <= 0 || Balance == int.MaxValue)
                return 0;

            int credited = (int)Math.Min(amount, int.MaxValue - Balance);
            _coins.Add(credited);
            _save.SaveInt(BalanceKey, Balance);
            BalanceChanged?.Invoke(Balance);
            return credited;
        }
    }
}
