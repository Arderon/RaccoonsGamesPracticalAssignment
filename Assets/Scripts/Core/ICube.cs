using UnityEngine;

namespace Game2048.Core
{
    /// <summary>
    /// Defines the public contract for any game cube.
    /// Code that operates on cubes depends on this interface, not on the concrete MonoBehaviour.
    /// Satisfies Dependency Inversion and enables future mock/test implementations.
    /// </summary>
    public interface ICube
    {
        /// <summary>Current Power-of-2 value (2, 4, 8, …).</summary>
        int Value { get; }

        /// <summary>Whether this cube is currently merging (guard against double-merge).</summary>
        bool IsMerging { get; }

        /// <summary>Whether this cube has already been launched by the player.</summary>
        bool IsLaunched { get; }

        /// <summary>Whether this cube has been launched and come to rest on the board.</summary>
        bool IsSettled { get; }

        /// <summary>The underlying Transform for positional queries.</summary>
        Transform Transform { get; }

        /// <summary>Applies a power value and refreshes visuals.</summary>
        void Initialize(int value);

        /// <summary>Applies physics launch impulse in the forward direction.</summary>
        void Launch(float force);

        /// <summary>Plays the merge VFX/animation, then destroys self.</summary>
        void PlayMergeAndDestroy();

        /// <summary>Upgrades this cube to a new value and plays upgrade VFX.</summary>
        void UpgradeTo(int newValue);

        /// <summary>Unique instance identifier (used for CubeData events).</summary>
        int InstanceId { get; }
    }
}