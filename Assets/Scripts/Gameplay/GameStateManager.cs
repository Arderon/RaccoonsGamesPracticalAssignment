using UnityEngine;
using Game2048.Events;

namespace Game2048.Gameplay
{
    /// <summary>
    /// Finite-state machine managing top-level game states.
    /// </summary>
    public sealed class GameStateManager : MonoBehaviour
    {
        private enum GameState
        {
            Idle,
            Playing,
            GameOver
        }

        private GameState _currentState = GameState.Idle;

        private void OnEnable()
        {
            GameEvents.OnGameOver += HandleGameOver;
        }

        private void OnDisable()
        {
            GameEvents.OnGameOver -= HandleGameOver;
        }

        private void Start()
        {
            TransitionTo(GameState.Playing);
        }

        public void RequestRestart()
        {
            if (_currentState == GameState.Idle) return;

            GameEvents.RaiseGameRestarted();
            TransitionTo(GameState.Playing);
        }

        private void TransitionTo(GameState next)
        {
            if (_currentState == next) return;

            OnExitState(_currentState);
            _currentState = next;
            OnEnterState(_currentState);
        }

        private void OnEnterState(GameState state)
        {
            switch (state)
            {
                case GameState.Playing:
                    GameEvents.RaiseGameStarted();
                    break;

                case GameState.GameOver:
                    // GameEvents.RaiseGameOver() was already raised by detector
                    break;
            }
        }

        private void OnExitState(GameState state)
        {
            // Cleanup hooks per state if needed in future
        }

        private void HandleGameOver()
        {
            TransitionTo(GameState.GameOver);
        }
    }
}