using UnityEngine;
using Game2048.Events;

namespace Game2048.Audio
{
    /// <summary>
    /// Simple audio manager that plays merge sound when cubes combine.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioConfig _audioConfig;
        [SerializeField] private AudioSource _audioSource;

        private void Awake()
        {
            if (_audioSource == null)
                _audioSource = GetComponent<AudioSource>();
        }

        private void OnEnable()
        {
            GameEvents.OnCubesMerged += HandleCubesMerged;
        }

        private void OnDisable()
        {
            GameEvents.OnCubesMerged -= HandleCubesMerged;
        }

        private void HandleCubesMerged(CubeData a, CubeData b, int newValue)
        {
            if (_audioConfig.CubeMerge != null && _audioSource != null)
                _audioSource.PlayOneShot(_audioConfig.CubeMerge);
        }
    }
}
