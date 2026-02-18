using System.Collections;
using UnityEngine;
using TMPro;
using Game2048.Data;
using Game2048.Events;

namespace Game2048.Core
{
    /// <summary>
    /// Concrete MonoBehaviour implementation of ICube.
    /// Handles physics, visuals, and merge behaviour for a single cube.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(Collider))]
    public sealed class Cube : MonoBehaviour, ICube
    {

        [SerializeField] private MeshRenderer _meshRenderer;

        [Header("Face Labels (assign exactly 6 in Inspector: Front, Back, Left, Right, Top, Bottom)")]
        [SerializeField] private TextMeshPro[] _faceLabels;

        private GameConfig _config;
        private CubePalette _palette;

        private Rigidbody _rigidbody;
        private int _value;
        private bool _isMerging;
        private bool _isLaunched;
        private bool _isSettled;
        private float _launchTime;
        private const float SettledCheckDelay = 0.5f;
        private MaterialPropertyBlock _propertyBlock;

        private static readonly int ColorPropertyId = Shader.PropertyToID("_BaseColor");

        public int Value => _value;
        public bool IsMerging => _isMerging;
        public bool IsLaunched => _isLaunched;
        public bool IsSettled => _isSettled;
        public Transform Transform => transform;
        public int InstanceId => GetInstanceID();

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _propertyBlock = new MaterialPropertyBlock();
        }

        private void FixedUpdate()
        {
            if (!_isLaunched || _isSettled) return;

            // Skip the check for the first 0.5s after launch so the cube has
            // time to leave the spawn point before we start measuring velocity.
            if (Time.time - _launchTime < SettledCheckDelay) return;

            if (_rigidbody.linearVelocity.magnitude <= _config.SettledSpeedThreshold)
                _isSettled = true;
        }


        /// <summary>
        /// Full initialisation. Call this instead of Start() to inject dependencies.
        /// </summary>
        public void Initialize(GameConfig config, CubePalette palette, int value)
        {
            _config = config;
            _palette = palette;

            _rigidbody.isKinematic = true;
            _isMerging = false;
            _isLaunched = false;
            _isSettled = false;
            _launchTime = 0f;

            SetValue(value);
        }

        public void Initialize(int value) => SetValue(value);

        public void Launch(float force)
        {
            if (_isLaunched) return;

            _isLaunched = true;
            _launchTime = Time.time;
            _rigidbody.isKinematic = false;
            _rigidbody.AddForce(transform.forward * force, ForceMode.Impulse);

            GameEvents.RaiseCubeLaunched(new CubeData(_value, InstanceId));
        }

        public void UpgradeTo(int newValue)
        {
            SetValue(newValue);

            // Small bounce effect on merge
            if (_rigidbody != null && !_rigidbody.isKinematic)
                _rigidbody.AddForce(Vector3.up * _config.MergeBounceForce, ForceMode.Impulse);

            StartCoroutine(PlayPulseAnimation());
        }

        public void PlayMergeAndDestroy()
        {
            _isMerging = true;
            StartCoroutine(DestroyAfterPulse());
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!_isLaunched || _isMerging) return;

            if (!collision.gameObject.TryGetComponent<ICube>(out ICube other)) return;
            if (other.IsMerging || !other.IsLaunched) return;
            if (other.Value != _value) return;

            float impulse = collision.impulse.magnitude / Time.fixedDeltaTime;

            if (impulse < _config.MinMergeImpulse) return;

            // only the "higher" instance ID initiates the merge to prevent double-calls
            if (InstanceId < other.InstanceId) return;

            MergeWith(other);
        }

        private void MergeWith(ICube other)
        {
            int newValue = _value + other.Value;
            int score = Mathf.RoundToInt(_value * 0.5f * _config.ScoreMultiplier);

            GameEvents.RaiseCubesMerged(
                new CubeData(_value, InstanceId),
                new CubeData(other.Value, other.InstanceId),
                newValue);

            GameEvents.RaiseScoreChanged(score);

            other.PlayMergeAndDestroy();
            UpgradeTo(newValue);
        }

        private void SetValue(int value)
        {
            _value = value;
            RefreshVisuals();
        }

        private void RefreshVisuals()
        {
            Color textColor = _palette != null ? _palette.GetTextColor(_value) : Color.white;
            string label = _value.ToString();

            foreach (TextMeshPro face in _faceLabels)
            {
                if (face == null) continue;
                face.text = label;
                face.color = textColor;
            }

            if (_meshRenderer != null && _palette != null)
            {
                _meshRenderer.GetPropertyBlock(_propertyBlock);
                _propertyBlock.SetColor(ColorPropertyId, _palette.GetCubeColor(_value));
                _meshRenderer.SetPropertyBlock(_propertyBlock);
            }
        }

        private IEnumerator PlayPulseAnimation()
        {
            float half = _config.MergePulseDuration * 0.5f;
            float elapsed = 0f;
            Vector3 original = Vector3.one;
            Vector3 peak = original * _config.MergePulseScale;

            // Scale up
            while (elapsed < half)
            {
                elapsed += Time.deltaTime;
                transform.localScale = Vector3.Lerp(original, peak, elapsed / half);
                yield return null;
            }

            elapsed = 0f;

            // Scale down
            while (elapsed < half)
            {
                elapsed += Time.deltaTime;
                transform.localScale = Vector3.Lerp(peak, original, elapsed / half);
                yield return null;
            }

            transform.localScale = original;
        }

        private IEnumerator DestroyAfterPulse()
        {
            yield return PlayPulseAnimation();
            Destroy(gameObject);
        }
    }
}