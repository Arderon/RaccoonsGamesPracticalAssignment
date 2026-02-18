using UnityEngine;

namespace Game2048.Data
{
    /// <summary>
    /// Single ScriptableObject containing all tunable game parameters.
    /// </summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "2048_3D/GameConfig")]
    public sealed class GameConfig : ScriptableObject
    {
        [Header("Cube Spawn")]
        [Tooltip("Probability (0-1) that a spawned cube has value 2. Remainder gives value 4.")]
        [Range(0f, 1f)]
        public float SpawnProbabilityFor2 = 0.75f;

        [Tooltip("X-axis range within which the cube can be dragged before launch.")]
        public float MaxDragOffsetX = 2.5f;

        [Header("Launch Physics")]
        [Tooltip("Force applied to the cube on launch (Rigidbody.AddForce).")]
        public float LaunchForce = 18f;

        [Tooltip("Minimum impulse magnitude in the collision direction to allow a merge.")]
        public float MinMergeImpulse = 3f;

        [Tooltip("How long (seconds) after a merge to wait before spawning the next cube.")]
        public float SpawnDelayAfterMerge = 0.4f;

        [Header("Board")]
        [Tooltip("World-space Z position where cubes are spawned.")]
        public float SpawnPositionZ = -6f;

        [Tooltip("World-space Z position that triggers Game Over (cubes too close to player).")]
        public float GameOverZThreshold = 5.5f;

        [Header("Input")]
        [Tooltip("Sensitivity multiplier for horizontal drag.")]
        public float DragSensitivity = 0.015f;

        [Header("VFX")]
        [Tooltip("Duration of the merge scale-pulse animation.")]
        public float MergePulseDuration = 0.25f;

        [Tooltip("Scale factor at peak of the merge pulse.")]
        public float MergePulseScale = 1.35f;

        [Tooltip("Upward impulse applied to the upgraded cube after a merge (bounce effect).")]
        public float MergeBounceForce = 2f;

        [Header("Physics")]
        [Tooltip("Rigidbody speed below which a launched cube is considered settled on the board.")]
        public float SettledSpeedThreshold = 0.1f;

        [Header("Scoring")]
        [Tooltip("Score is calculated as (mergedValue / 2). This multiplier scales it.")]
        public float ScoreMultiplier = 1f;
    }
}