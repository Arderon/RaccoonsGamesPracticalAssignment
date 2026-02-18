using UnityEngine;
using Game2048.Events;

namespace Game2048.Gameplay
{
    /// <summary>
    /// Destroys all active cubes on the board when the game restarts.
    /// </summary>
    public sealed class BoardCleaner : MonoBehaviour
    {
        private void OnEnable()
        {
            GameEvents.OnGameRestarted += HandleGameRestarted;
        }

        private void OnDisable()
        {
            GameEvents.OnGameRestarted -= HandleGameRestarted;
        }

        private void HandleGameRestarted()
        {
            ClearBoard();
        }

        private void ClearBoard()
        {
            GameObject[] cubes = GameObject.FindGameObjectsWithTag("Cube");

            foreach (GameObject cube in cubes)
                Destroy(cube);
        }
    }
}
