using System;
using Enums;

namespace Currency
{
    public static class CurrencyFactory
    {
        public static ICurrency Create(CurrencyType type, int initialBalance = 0)
        {
            switch (type)
            {
                case CurrencyType.Coin:
                    return new Coin(initialBalance);
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, "Unsupported currency type.");
            }
        }
    }
}
