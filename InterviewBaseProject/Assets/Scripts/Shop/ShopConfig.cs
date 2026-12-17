using System;
using UnityEngine;

namespace Shop
{
    public enum ShopItemCategory
    {
        PowerUp,
        PlayerTheme,
        WorldTheme
    }

    [Serializable]
    public sealed class ShopConfig
    {
        public ShopSection[] sections;
    }

    [Serializable]
    public sealed class ShopSection
    {
        public string id;
        public string displayName;
        public int displayOrder;
        public ShopItem[] items;
    }

    [Serializable]
    public sealed class ShopItem
    {
        public string id;
        public string displayName;
        public string description;
        public string iconKey;
        public string tint;
        public float durationSeconds;
        public Color Tint { get; private set; } = Color.white;
        public int displayOrder;
        public bool isAvailable;

        [SerializeField] private string category;
        [SerializeField] private double coinPrice;

        public ShopItemCategory Category { get; private set; }
        public int CoinPrice => (int)coinPrice;

        internal bool TryValidate(out string error)
        {
            if (!Enum.TryParse(category, out ShopItemCategory parsed) ||
                !Enum.IsDefined(typeof(ShopItemCategory), parsed) || parsed.ToString() != category)
            {
                error = $"Invalid category '{category}' for item '{id}'.";
                return false;
            }

            if (coinPrice <= 0 || coinPrice > int.MaxValue || coinPrice != Math.Truncate(coinPrice))
            {
                error = $"Invalid coin price for item '{id}'. Expected a positive whole number.";
                return false;
            }

            if (!string.IsNullOrEmpty(tint))
            {
                if (!ColorUtility.TryParseHtmlString(tint, out Color color) || color.a != 1f)
                {
                    error = $"Invalid opaque tint for item '{id}'.";
                    return false;
                }
                Tint = color;
            }
            else
                Tint = Color.white;

            Category = parsed;
            error = null;
            return true;
        }
    }
}
