using UnityEngine;

namespace Game2048.Audio
{
    /// <summary>
    /// ScriptableObject containing audio clip for cube merge sound.
    /// Create via: Assets > Create > 2048_3D > AudioConfig
    /// </summary>
    [CreateAssetMenu(fileName = "AudioConfig", menuName = "2048_3D/AudioConfig")]
    public sealed class AudioConfig : ScriptableObject
    {
        [Tooltip("Sound when two cubes merge successfully.")]
        public AudioClip CubeMerge;
    }
}
