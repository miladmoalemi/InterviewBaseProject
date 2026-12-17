using System.Collections.Generic;
using ScriptableObjects.Services;
using Shop;
using TMPro;
using UnityEngine;

namespace UI
{
    public sealed class ShopPanel : MonoBehaviour
    {
        [SerializeField] private RectTransform content;
        [SerializeField] private TextMeshProUGUI sectionTemplate;
        [SerializeField] private ShopItemView itemTemplate;
        [SerializeField] private TextMeshProUGUI message;

        private readonly List<ShopItemView> _rows = new List<ShopItemView>();
        private ShopService _shop;

        private void Start()
        {
            _shop = PlayerPrefsSaveService.Main.Shop;
            foreach (ShopSection section in _shop.Sections)
            {
                var heading = Instantiate(sectionTemplate, content);
                heading.text = section.displayName;
                heading.gameObject.SetActive(true);

                foreach (ShopItem item in section.items)
                {
                    var row = Instantiate(itemTemplate, content);
                    row.Bind(item, Select);
                    row.gameObject.SetActive(true);
                    _rows.Add(row);
                }
            }

            if (_rows.Count == 0)
                ShowMessage("Shop unavailable", true);
            Refresh();
        }

        private void Select(ShopItem item)
        {
            if (item.Category != ShopItemCategory.PowerUp && _shop.Quantity(item) > 0)
            {
                bool equipped = _shop.Equip(item.id);
                ShowMessage(equipped ? item.displayName + " equipped" : "Cannot equip this theme", !equipped);
            }
            else
            {
                switch (_shop.Buy(item.id))
                {
                    case PurchaseResult.Success:
                        ShowMessage(item.displayName + " purchased", false);
                        break;
                    case PurchaseResult.InsufficientCoins:
                        ShowMessage("Not enough Coins", true);
                        break;
                    case PurchaseResult.InventoryFull:
                        ShowMessage("Inventory full", true);
                        break;
                    default:
                        ShowMessage("Item unavailable", true);
                        break;
                }
            }
            Refresh();
        }

        private void Refresh()
        {
            foreach (ShopItemView row in _rows)
                row.Refresh(_shop);
        }

        private void ShowMessage(string text, bool error)
        {
            message.color = error ? new Color32(186, 49, 61, 255) : new Color32(17, 116, 95, 255);
            message.text = text;
        }
    }
}
