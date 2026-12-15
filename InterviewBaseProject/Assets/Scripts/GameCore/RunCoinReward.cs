using System;
using ScriptableObjects.GameEvents;
using ScriptableObjects.Services;
using UnityEngine;

namespace GameCore
{
    public class RunCoinReward : MonoBehaviour
    {
        private const int CoinsPerStar = 5;

        [SerializeField] private NullEvent onBallStartMoving;
        [SerializeField] private IntEvent onScoreChanged;
        [SerializeField] private NullEvent onGameEnded;

        private int _stars;
        private bool _running;

        public event Action<int> RewardGranted;

        private void OnEnable()
        {
            onBallStartMoving.OnEventRaised += BeginRun;
            onScoreChanged.OnEventRaised += CollectStar;
            onGameEnded.OnEventRaised += FinishRun;
        }

        private void OnDisable()
        {
            onBallStartMoving.OnEventRaised -= BeginRun;
            onScoreChanged.OnEventRaised -= CollectStar;
            onGameEnded.OnEventRaised -= FinishRun;
        }

        private void BeginRun()
        {
            _stars = 0;
            _running = true;
        }

        private void CollectStar(int score)
        {
            if (_running)
                _stars++;
        }

        private void FinishRun()
        {
            if (!_running)
                return;

            _running = false;
            int earned = PlayerPrefsSaveService.Main.Coins.GrantReward((long)_stars * CoinsPerStar);
            RewardGranted?.Invoke(earned);
        }
    }
}
