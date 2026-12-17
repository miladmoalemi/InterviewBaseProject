using System;
using ScriptableObjects.Services;
using Shop;
using UnityEngine;

namespace GameCore
{
    public sealed class RunPowerUps
    {
        public const string ShieldId = "shield";
        public const string DoubleScoreId = "double-score";

        private float _doubleScoreUntil;
        public bool Running { get; private set; }
        public bool ShieldActive { get; private set; }
        public int SecondsLeft => Mathf.CeilToInt(Mathf.Max(0f, _doubleScoreUntil - Time.time));
        public int ScoreMultiplier => Time.time < _doubleScoreUntil ? 2 : 1;

        public event Action Changed;

        internal void Begin()
        {
            Running = true;
            Changed?.Invoke();
        }

        internal void End()
        {
            Running = false;
            ShieldActive = false;
            _doubleScoreUntil = 0f;
            Changed?.Invoke();
        }

        public bool TryActivate(string id)
        {
            if (!Running)
                return false;

            ShopService shop = PlayerPrefsSaveService.Main.Shop;
            ShopItem item = shop.FindPowerUp(id);
            if (item == null)
                return false;

            switch (id)
            {
                case ShieldId:
                    if (ShieldActive || !shop.TryConsumePowerUp(id))
                        return false;
                    ShieldActive = true;
                    break;

                case DoubleScoreId:
                    float duration = item.durationSeconds;
                    if (ScoreMultiplier != 1 || !(duration > 0f) || float.IsInfinity(duration) ||
                        !shop.TryConsumePowerUp(id))
                        return false;
                    _doubleScoreUntil = Time.time + duration;
                    break;

                default:
                    return false;
            }

            Changed?.Invoke();
            return true;
        }

        internal bool AbsorbCollision()
        {
            if (!ShieldActive)
                return false;

            ShieldActive = false;
            Changed?.Invoke();
            return true;
        }
    }
}
