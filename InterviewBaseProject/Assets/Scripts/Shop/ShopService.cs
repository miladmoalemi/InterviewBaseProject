using System;
using System.Collections.Generic;
using ScriptableObjects.Services;

namespace Shop
{
    public enum PurchaseResult
    {
        Success,
        Unavailable,
        AlreadyOwned,
        InsufficientCoins,
        InventoryFull
    }

    public sealed class ShopService
    {
        private readonly PlayerPrefsSaveService _save;
        private readonly Dictionary<string, ShopItem> _items = new Dictionary<string, ShopItem>();

        public event Action InventoryChanged;

        public ShopSection[] Sections { get; }

        public ShopService(PlayerPrefsSaveService save)
        {
            _save = save;
            Sections = ShopConfigLoader.Load();
            foreach (ShopSection section in Sections)
                foreach (ShopItem item in section.items)
                    _items.Add(item.id, item);
        }

        private static string QuantityKey(ShopItem item) => $"Shop.{item.Category}.{item.id}";
        private static string EquippedKey(ShopItemCategory category) => $"Shop.Equipped.{category}";

        public int Quantity(ShopItem item) => Math.Max(0, _save.LoadInt(QuantityKey(item)));

        public ShopItem FindPowerUp(string id)
        {
            return id != null && _items.TryGetValue(id, out ShopItem item) &&
                   item.Category == ShopItemCategory.PowerUp ? item : null;
        }

        public int PowerUpQuantity(string id)
        {
            ShopItem item = FindPowerUp(id);
            return item == null ? 0 : Quantity(item);
        }

        internal bool TryConsumePowerUp(string id)
        {
            ShopItem item = FindPowerUp(id);
            if (item == null)
                return false;

            int quantity = Quantity(item);
            if (quantity == 0)
                return false;

            _save.SaveInt(QuantityKey(item), quantity - 1);
            InventoryChanged?.Invoke();
            return true;
        }

        public PurchaseResult Buy(string id)
        {
            if (id == null || !_items.TryGetValue(id, out ShopItem item) || !item.isAvailable)
                return PurchaseResult.Unavailable;

            int quantity = Quantity(item);
            if (item.Category != ShopItemCategory.PowerUp && quantity > 0)
                return PurchaseResult.AlreadyOwned;

            if (quantity == int.MaxValue)
                return PurchaseResult.InventoryFull;

            if (!_save.Coins.TryPurchase(item.CoinPrice, QuantityKey(item), quantity + 1))
                return PurchaseResult.InsufficientCoins;

            InventoryChanged?.Invoke();
            return PurchaseResult.Success;
        }

        public bool Equip(string id)
        {
            if (id == null || !_items.TryGetValue(id, out ShopItem item) ||
                item.Category == ShopItemCategory.PowerUp || Quantity(item) == 0)
                return false;

            _save.SaveString(EquippedKey(item.Category), id);
            return true;
        }

        public ShopItem Equipped(ShopItemCategory category)
        {
            if (category == ShopItemCategory.PowerUp)
                return null;

            string id = _save.LoadString(EquippedKey(category));
            return _items.TryGetValue(id, out ShopItem item) && item.Category == category && Quantity(item) > 0
                ? item : null;
        }
    }
}
