using System;
using UnityEngine;

namespace Game2048.Data
{
    /// <summary>
    /// Maps Power-of-2 values to colors for cube materials.
    /// Keeping visual data separate from logic data (SRP).
    /// </summary>
    [CreateAssetMenu(fileName = "CubePalette", menuName = "2048_3D/CubePalette")]
    public sealed class CubePalette : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public int Value;
            public Color CubeColor;
            public Color TextColor;
        }

        [SerializeField] private Entry[] _entries;

        [SerializeField] private Color _defaultCubeColor = Color.gray;
        [SerializeField] private Color _defaultTextColor = Color.white;

        /// <summary>Returns the cube color for a given Power-of-2 value.</summary>
        public Color GetCubeColor(int value)
        {
            foreach (Entry e in _entries)
                if (e.Value == value) return e.CubeColor;
            return _defaultCubeColor;
        }

        /// <summary>Returns the label text color for a given Power-of-2 value.</summary>
        public Color GetTextColor(int value)
        {
            foreach (Entry e in _entries)
                if (e.Value == value) return e.TextColor;
            return _defaultTextColor;
        }
    }
}
