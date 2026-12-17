using GameCore;
using ScriptableObjects.Services;
using Shop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public sealed class PowerUpHud : MonoBehaviour
    {
        [SerializeField] private GameObject controls;
        [SerializeField] private Button shieldButton;
        [SerializeField] private Button doubleScoreButton;
        [SerializeField] private TextMeshProUGUI shieldCount;
        [SerializeField] private TextMeshProUGUI doubleScoreCount;
        [SerializeField] private TextMeshProUGUI shieldStatus;
        [SerializeField] private TextMeshProUGUI doubleScoreStatus;

        private ShopService _shop;
        private RunPowerUps _powers;
        private int _seconds;

        private void Awake()
        {
            _shop = PlayerPrefsSaveService.Main.Shop;
            _powers = FindFirstObjectByType<BallController>(FindObjectsInactive.Include).PowerUps;
            shieldButton.onClick.AddListener(() => _powers.TryActivate(RunPowerUps.ShieldId));
            doubleScoreButton.onClick.AddListener(() => _powers.TryActivate(RunPowerUps.DoubleScoreId));
        }

        private void OnEnable()
        {
            _powers.Changed += Refresh;
            _shop.InventoryChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            _powers.Changed -= Refresh;
            _shop.InventoryChanged -= Refresh;
        }

        private void Update()
        {
            if (_powers.Running && _seconds != _powers.SecondsLeft)
                Refresh();
        }

        private void Refresh()
        {
            controls.SetActive(_powers.Running);
            _seconds = _powers.SecondsLeft;
            int shields = _shop.PowerUpQuantity(RunPowerUps.ShieldId);
            int doubles = _shop.PowerUpQuantity(RunPowerUps.DoubleScoreId);

            shieldCount.text = shields.ToString();
            doubleScoreCount.text = doubles.ToString();
            shieldStatus.text = _powers.ShieldActive ? "Active" : "Shield";
            doubleScoreStatus.text = _seconds > 0 ? _seconds + "s" : "Double Score";

            shieldButton.interactable = _powers.Running && shields > 0 && !_powers.ShieldActive;
            doubleScoreButton.interactable = _powers.Running && doubles > 0 && _seconds == 0;
        }
    }
}
