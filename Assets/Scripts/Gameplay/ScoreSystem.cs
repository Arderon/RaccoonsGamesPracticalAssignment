using UnityEngine;
using Game2048.Events;

namespace Game2048.Gameplay
{
    /// <summary>
    /// Tracks and persists the player's score.
    /// </summary>
    public sealed class ScoreSystem : MonoBehaviour
    {
        private int _currentScore;
        private int _bestScore;

        private const string BestScoreKey = "BestScore";

        private void Awake()
        {
            _bestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
        }

        private void OnEnable()
        {
            GameEvents.OnScoreChanged  += HandleScoreChanged;
            GameEvents.OnGameRestarted += HandleGameRestarted;
        }

        private void OnDisable()
        {
            GameEvents.OnScoreChanged  -= HandleScoreChanged;
            GameEvents.OnGameRestarted -= HandleGameRestarted;
        }

        public int CurrentScore => _currentScore;
        public int BestScore => _bestScore;

        private void HandleScoreChanged(int delta)
        {
            _currentScore += delta;

            if (_currentScore > _bestScore)
            {
                _bestScore = _currentScore;
                PlayerPrefs.SetInt(BestScoreKey, _bestScore);
            }

            GameEvents.RaiseScoreTotalUpdated(_currentScore);
        }

        private void HandleGameRestarted()
        {
            _currentScore = 0;
            GameEvents.RaiseScoreTotalUpdated(_currentScore);
        }
    }
}
