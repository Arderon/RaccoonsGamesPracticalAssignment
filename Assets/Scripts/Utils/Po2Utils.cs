using System.Collections.Generic;
using UnityEngine;

namespace Game2048.Utils
{
    /// <summary>
    /// Stateless utility methods for Power-of-2 calculations.
    /// </summary>
    public static class Po2Utils
    {
        /// <summary>Returns true if <paramref name="value"/> is a positive power of 2.</summary>
        public static bool IsPowerOfTwo(int value)
            => value > 0 && (value & (value - 1)) == 0;

        /// <summary>
        /// Returns the exponent N such that 2^N == <paramref name="value"/>.
        /// Caller must ensure <paramref name="value"/> is a valid power of 2.
        /// </summary>
        public static int GetExponent(int value)
            => Mathf.RoundToInt(Mathf.Log(value, 2));

        /// <summary>
        /// Score gained from a single merge of two cubes with the same value.
        /// </summary>
        public static int MergeScore(int singleCubeValue)
            => singleCubeValue;

        /// <summary>
        /// Generates all valid Po2 values up to (and including) <paramref name="maxValue"/>.
        /// Cached to avoid allocating on every call.
        /// </summary>
        private static readonly Dictionary<int, int[]> _po2Cache = new();

        public static int[] GetPo2Sequence(int maxValue)
        {
            if (_po2Cache.TryGetValue(maxValue, out int[] cached)) return cached;

            var list = new List<int>();
            for (int v = 2; v <= maxValue; v <<= 1)
                list.Add(v);

            int[] result = list.ToArray();
            _po2Cache[maxValue] = result;
            return result;
        }
    }
}
