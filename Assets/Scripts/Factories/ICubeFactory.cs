using Game2048.Core;

namespace Game2048.Factories
{
    /// <summary>
    /// Abstract factory contract for cube creation.
    /// Decouples the spawning location from how cubes are instantiated,
    /// enabling pool-backed or test implementations without changing consumers.
    /// </summary>
    public interface ICubeFactory
    {
        /// <summary>Creates a cube with a random Po2 value per game rules.</summary>
        ICube CreateRandom();

        /// <summary>Creates a cube with an explicit value.</summary>
        ICube CreateWithValue(int value);
    }
}
