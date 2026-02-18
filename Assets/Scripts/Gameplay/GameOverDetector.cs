using System.Collections;
using UnityEngine;
using Game2048.Core;
using Game2048.Data;
using Game2048.Events;

namespace Game2048.Gameplay
{
    /// <summary>
    /// Monitors the board for game-over conditions.
    /// </summary>
    public sealed class GameOverDetector : MonoBehaviour
    {
        [SerializeField] private GameConfig _config;

        [Tooltip("Seconds between board scans.")]
        [SerializeField, Range(0.1f, 1f)]
        private float _scanInterval = 0.25f;

        private bool _isGameOver;
        private bool _isScanning;

        private void OnEnable()
        {
            _isGameOver = false;
            _isScanning = false;

            GameEvents.OnGameStarted += HandleGameStarted;
            GameEvents.OnGameRestarted += HandleGameRestarted;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStarted -= HandleGameStarted;
            GameEvents.OnGameRestarted -= HandleGameRestarted;
            StopAllCoroutines();
        }

        private void HandleGameStarted()
        {
            if (_isScanning) return;
            _isScanning = true;
            StartCoroutine(ScanRoutine());
        }

        private void HandleGameRestarted()
        {
            StopAllCoroutines();
            _isGameOver = false;
            _isScanning = true;
            StartCoroutine(ScanRoutine());
        }

        private IEnumerator ScanRoutine()
        {
            WaitForSeconds wait = new(_scanInterval);

            while (!_isGameOver)
            {
                yield return wait;
                CheckBoard();
            }

            _isScanning = false;
        }

        private void CheckBoard()
        {
            GameObject[] cubeObjects = GameObject.FindGameObjectsWithTag("Cube");

            foreach (GameObject cubeObject in cubeObjects)
            {
                if (!cubeObject.TryGetComponent<ICube>(out ICube cube)) continue;

                // Only settled cubes count — pending and in-flight cubes are ignored
                if (!cube.IsSettled || !cube.IsLaunched) continue;

                if (cubeObject.transform.position.z <= _config.GameOverZThreshold)
                {
                    TriggerGameOver();
                    return;
                }
            }
        }

        private void TriggerGameOver()
        {
            if (_isGameOver) return;
            _isGameOver = true;
            GameEvents.RaiseGameOver();
        }
    }
}