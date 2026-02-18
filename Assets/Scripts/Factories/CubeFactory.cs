using UnityEngine;
using UnityEngine.Pool;
using Game2048.Core;
using Game2048.Data;
using Game2048.Events;

namespace Game2048.Factories
{
    /// <summary>
    /// Concrete cube factory that spawns cubes using Unity's built-in ObjectPool
    /// to avoid repeated Instantiate/Destroy calls (performance).
    /// </summary>
    public sealed class CubeFactory : MonoBehaviour, ICubeFactory
    {
        [Header("Dependencies")]
        [SerializeField] private Cube _cubePrefab;
        [SerializeField] private GameConfig _config;
        [SerializeField] private CubePalette _palette;

        [Header("Pool Settings")]
        [SerializeField] private int _defaultPoolCapacity = 16;
        [SerializeField] private int _maxPoolSize         = 64;

        private ObjectPool<Cube> _pool;

        private void Awake()
        {
            _pool = new ObjectPool<Cube>(
                createFunc:        CreatePooledCube,
                actionOnGet:       OnGetFromPool,
                actionOnRelease:   OnReleaseToPool,
                actionOnDestroy:   OnDestroyPooledCube,
                collectionCheck:   false,
                defaultCapacity:   _defaultPoolCapacity,
                maxSize:           _maxPoolSize);
        }

        private void OnDestroy()
        {
            _pool?.Dispose();
        }

        public ICube CreateRandom()
        {
            int value = Random.value < _config.SpawnProbabilityFor2 ? 2 : 4;
            return CreateWithValue(value);
        }

        public ICube CreateWithValue(int value)
        {
            Cube cube = _pool.Get();
            cube.Initialize(_config, _palette, value);

            GameEvents.RaiseCubeSpawned(new CubeData(value, cube.InstanceId));

            return cube;
        }

        private Cube CreatePooledCube()
        {
            Cube cube = Instantiate(_cubePrefab, transform);
            return cube;
        }

        private static void OnGetFromPool(Cube cube)
        {
            cube.gameObject.SetActive(true);
        }

        private static void OnReleaseToPool(Cube cube)
        {
            cube.gameObject.SetActive(false);
        }

        private static void OnDestroyPooledCube(Cube cube)
        {
            if (cube != null)
                Destroy(cube.gameObject);
        }
    }
}
