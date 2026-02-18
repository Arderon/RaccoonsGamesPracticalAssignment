using System;

namespace Game2048.Events
{
    /// <summary>
    /// Centralized static event bus for decoupled communication between systems.
    /// </summary>
    public static class GameEvents
    {
        // Cube lifecycle events
        public static event Action<CubeData> OnCubeSpawned;
        public static event Action<CubeData> OnCubeLaunched;
        public static event Action<CubeData, CubeData, int> OnCubesMerged;

        // Score events
        public static event Action<int> OnScoreChanged;
        public static event Action<int> OnScoreTotalUpdated;

        // Game state events
        public static event Action OnGameStarted;
        public static event Action OnGameOver;
        public static event Action OnGameRestarted;

        // Input events
        public static event Action<float> OnDragHorizontal;   // normalized delta [-1..1]
        public static event Action OnLaunchRequested;

        public static void RaiseCubeSpawned(CubeData data)                        => OnCubeSpawned?.Invoke(data);
        public static void RaiseCubeLaunched(CubeData data)                       => OnCubeLaunched?.Invoke(data);
        public static void RaiseCubesMerged(CubeData a, CubeData b, int newValue) => OnCubesMerged?.Invoke(a, b, newValue);
        public static void RaiseScoreChanged(int delta)                           => OnScoreChanged?.Invoke(delta);
        public static void RaiseScoreTotalUpdated(int total)                      => OnScoreTotalUpdated?.Invoke(total);
        public static void RaiseGameStarted()                                     => OnGameStarted?.Invoke();
        public static void RaiseGameOver()                                        => OnGameOver?.Invoke();
        public static void RaiseGameRestarted()                                   => OnGameRestarted?.Invoke();
        public static void RaiseDragHorizontal(float normalizedDelta)             => OnDragHorizontal?.Invoke(normalizedDelta);
        public static void RaiseLaunchRequested()                                 => OnLaunchRequested?.Invoke();

        /// <summary>
        /// Clears all subscriptions. Call on scene unload to prevent memory leaks.
        /// </summary>
        public static void ClearAllEvents()
        {
            OnCubeSpawned       = null;
            OnCubeLaunched      = null;
            OnCubesMerged       = null;
            OnScoreChanged      = null;
            OnScoreTotalUpdated = null;
            OnGameStarted       = null;
            OnGameOver          = null;
            OnGameRestarted     = null;
            OnDragHorizontal    = null;
            OnLaunchRequested   = null;
        }
    }
}
