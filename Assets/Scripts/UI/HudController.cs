using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Game2048.Events;
using Game2048.Gameplay;

namespace Game2048.UI
{
    /// <summary>
    /// Drives all in-game HUD elements: score display, best score, and game-over overlay.
    /// </summary>
    public sealed class HudController : MonoBehaviour
    {
        [Header("Score")]
        [SerializeField] private TextMeshProUGUI _scoreLabel;
        [SerializeField] private TextMeshProUGUI _bestScoreLabel;

        [Header("Game Over Panel")]
        [SerializeField] private GameObject      _gameOverPanel;
        [SerializeField] private TextMeshProUGUI _finalScoreLabel;
        [SerializeField] private Button          _restartButton;

        [Header("References")]
        [SerializeField] private GameStateManager _gameStateManager;
        [SerializeField] private ScoreSystem      _scoreSystem;

        private void Awake()
        {
            _gameOverPanel.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvents.OnScoreTotalUpdated += HandleScoreUpdated;
            GameEvents.OnGameOver          += HandleGameOver;
            GameEvents.OnGameRestarted     += HandleGameRestarted;

            _restartButton.onClick.AddListener(OnRestartClicked);
        }

        private void OnDisable()
        {
            GameEvents.OnScoreTotalUpdated -= HandleScoreUpdated;
            GameEvents.OnGameOver          -= HandleGameOver;
            GameEvents.OnGameRestarted     -= HandleGameRestarted;

            _restartButton.onClick.RemoveListener(OnRestartClicked);
        }

        private void Start()
        {
            RefreshBestScore();
            SetScore(0);
        }

        private void HandleScoreUpdated(int total)
        {
            SetScore(total);
        }

        private void HandleGameOver()
        {
            _finalScoreLabel.text = $"{_scoreSystem.CurrentScore}";
            _gameOverPanel.SetActive(true);
            RefreshBestScore();
        }

        private void HandleGameRestarted()
        {
            _gameOverPanel.SetActive(false);
            SetScore(0);
        }

        private void OnRestartClicked()
        {
            _gameStateManager.RequestRestart();
        }

        private void SetScore(int value)
        {
            if (_scoreLabel != null)
                _scoreLabel.text = $"{value}";
        }

        private void RefreshBestScore()
        {
            if (_bestScoreLabel != null && _scoreSystem != null)
                _bestScoreLabel.text = $"Best: {_scoreSystem.BestScore}";
        }
    }
}
