using UnityEngine;
using Game2048.Events;

namespace Game2048.Utils
{
    /// <summary>
    /// Ensures the static GameEvents bus is wiped when the scene unloads.
    /// Prevents stale subscriptions leaking into the next scene load.
    /// </summary>
    public sealed class SceneEventCleaner : MonoBehaviour
    {
        private void OnDestroy()
        {
            GameEvents.ClearAllEvents();
        }
    }
}
