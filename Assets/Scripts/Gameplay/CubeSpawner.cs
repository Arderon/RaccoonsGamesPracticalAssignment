using System.Collections;
using UnityEngine;
using Game2048.Core;
using Game2048.Data;
using Game2048.Events;
using Game2048.Factories;

namespace Game2048.Gameplay
{
    /// <summary>
    /// Manages the lifecycle of the "ready-to-launch" cube:
    ///   1. Spawns a new cube at the start position.
    ///   2. Repositions it horizontally as the player drags.
    ///   3. Launches it on pointer-up.
    ///   4. Waits for a brief delay, then spawns the next cube.
    /// </summary>
    public sealed class CubeSpawner : MonoBehaviour
    {
        [SerializeField] private GameConfig _config;
        [SerializeField] private CubeFactory _cubeFactory;
        [SerializeField] private Transform _spawnPoint;

        private ICube _pendingCube;
        private ICubeFactory _factory;
        private bool _isGameOver;
        private bool _isWaitingToSpawn;

        private void Awake()
        {
            _factory = _cubeFactory;
        }

        private void OnEnable()
        {
            GameEvents.OnDragHorizontal += HandleDrag;
            GameEvents.OnLaunchRequested += HandleLaunch;
            GameEvents.OnCubesMerged += HandleMerge;
            GameEvents.OnGameStarted += HandleGameStarted;
            GameEvents.OnGameOver += HandleGameOver;
            GameEvents.OnGameRestarted += HandleGameRestarted;
        }

        private void OnDisable()
        {
            GameEvents.OnDragHorizontal -= HandleDrag;
            GameEvents.OnLaunchRequested -= HandleLaunch;
            GameEvents.OnCubesMerged -= HandleMerge;
            GameEvents.OnGameStarted -= HandleGameStarted;
            GameEvents.OnGameOver -= HandleGameOver;
            GameEvents.OnGameRestarted -= HandleGameRestarted;
        }

        private void HandleGameStarted()
        {
            _isGameOver = false;
            SpawnNextCube();
        }

        private void HandleGameOver()
        {
            _isGameOver = true;
        }

        private void HandleGameRestarted()
        {
            _isGameOver = false;
            _isWaitingToSpawn = false;
            _pendingCube = null;

            StopAllCoroutines();
        }

        private void HandleDrag(float normalizedDelta)
        {
            if (_pendingCube == null || _isGameOver) return;

            Vector3 pos = _pendingCube.Transform.position;
            float newX = Mathf.Clamp(
                pos.x + normalizedDelta,
                -_config.MaxDragOffsetX,
                 _config.MaxDragOffsetX);

            _pendingCube.Transform.position = new Vector3(newX, pos.y, pos.z);
        }

        private void HandleLaunch()
        {
            if (_pendingCube == null || _isGameOver || _isWaitingToSpawn) return;

            _pendingCube.Launch(_config.LaunchForce);
            _pendingCube = null;

            StartCoroutine(SpawnAfterDelay(_config.SpawnDelayAfterMerge));
        }

        private void HandleMerge(CubeData a, CubeData b, int newValue)
        {
            // No action needed here; future systems can hook in
        }

        private void SpawnNextCube()
        {
            if (_isGameOver) return;

            ICube cube = _factory.CreateRandom();
            cube.Transform.position = _spawnPoint.position;
            cube.Transform.rotation = _spawnPoint.rotation;

            _pendingCube = cube;
        }

        private IEnumerator SpawnAfterDelay(float delay)
        {
            _isWaitingToSpawn = true;
            yield return new WaitForSeconds(delay);
            _isWaitingToSpawn = false;
            SpawnNextCube();
        }
    }
}