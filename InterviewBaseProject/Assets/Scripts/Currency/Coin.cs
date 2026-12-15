using System;

namespace Currency
{
    public sealed class Coin : ICurrency
    {
        private int _balance;

        public Coin(int initialBalance = 0)
        {
            if (initialBalance < 0)
                throw new ArgumentOutOfRangeException(nameof(initialBalance));

            _balance = initialBalance;
        }

        public void Add(int amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            _balance = _balance + amount;
        }

        public bool Spend(int amount)
        {
            if (amount <= 0 || amount > _balance)
                return false;

            _balance -= amount;
            return true;
        }

        public int GetBalance()
        {
            return _balance;
        }
    }
}
