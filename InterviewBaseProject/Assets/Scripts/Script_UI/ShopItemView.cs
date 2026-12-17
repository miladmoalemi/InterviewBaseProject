using System;
using Shop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public sealed class ShopItemView : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI title;
        [SerializeField] private TextMeshProUGUI description;
        [SerializeField] private TextMeshProUGUI price;
        [SerializeField] private TextMeshProUGUI status;
        [SerializeField] private Button action;
        [SerializeField] private TextMeshProUGUI actionLabel;

        private ShopItem _item;

        public void Bind(ShopItem item, Action<ShopItem> select)
        {
            _item = item;
            gameObject.name = item.id;
            title.text = item.displayName;
            description.text = item.description;
            price.text = item.CoinPrice + " Coins";
            var sprite = string.IsNullOrEmpty(item.iconKey) ? null : Resources.Load<Sprite>(item.iconKey);
            if (sprite != null)
            {
                icon.sprite = sprite;
                icon.color = item.Tint;
            }
            action.onClick.AddListener(() => select(item));
        }

        public void Refresh(ShopService shop)
        {
            int quantity = shop.Quantity(_item);
            bool powerUp = _item.Category == ShopItemCategory.PowerUp;
            bool owned = !powerUp && quantity > 0;
            bool equipped = shop.Equipped(_item.Category) == _item;

            status.text = powerUp ? $"Owned x{quantity}" : owned ? "Owned" : "";
            actionLabel.text = equipped ? "Equipped" : owned ? "Equip" : _item.isAvailable ? "Buy" : "Unavailable";
            action.interactable = !equipped && (owned || _item.isAvailable);
        }
    }
}
