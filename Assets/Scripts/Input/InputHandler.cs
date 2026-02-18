using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Game2048.Data;
using Game2048.Events;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace Game2048.Input
{
    /// <summary>
    /// Reads pointer input via Unity Input System.
    /// </summary>
    public sealed class InputHandler : MonoBehaviour
    {
        [SerializeField] private GameConfig _config;

        private bool _isTracking;
        private float _previousX;

        private void OnEnable()
        {
            EnhancedTouchSupport.Enable();
            Touch.onFingerDown += OnFingerDown;
            Touch.onFingerMove += OnFingerMove;
            Touch.onFingerUp += OnFingerUp;

            GameEvents.OnGameRestarted += HandleGameRestarted;
        }

        private void OnDisable()
        {
            Touch.onFingerDown -= OnFingerDown;
            Touch.onFingerMove -= OnFingerMove;
            Touch.onFingerUp -= OnFingerUp;
            EnhancedTouchSupport.Disable();

            GameEvents.OnGameRestarted -= HandleGameRestarted;
        }

        private void Update()
        {
            if (Mouse.current == null) return;
            if (Touch.activeTouches.Count > 0) return;

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                // Block input if pressing on any UI element
                if (IsPointerOverUI()) return;
                OnMouseDown();
            }
            else if (_isTracking && Mouse.current.leftButton.isPressed)
            {
                float currentX = Mouse.current.position.ReadValue().x;
                float delta = currentX - _previousX;

                if (Mathf.Abs(delta) > Mathf.Epsilon)
                {
                    GameEvents.RaiseDragHorizontal(delta * _config.DragSensitivity);
                    _previousX = currentX;
                }
            }
            else if (_isTracking && Mouse.current.leftButton.wasReleasedThisFrame)
            {
                _isTracking = false;
                GameEvents.RaiseLaunchRequested();
            }
        }

        private void OnFingerDown(Finger finger)
        {
            if (finger.index != 0) return;

            // Block input if touching a UI element
            if (IsPointerOverUI(finger.screenPosition)) return;

            _isTracking = true;
            _previousX = finger.screenPosition.x;
        }

        private void OnFingerMove(Finger finger)
        {
            if (!_isTracking || finger.index != 0) return;

            float currentX = finger.screenPosition.x;
            float delta = currentX - _previousX;

            if (Mathf.Abs(delta) > Mathf.Epsilon)
            {
                GameEvents.RaiseDragHorizontal(delta * _config.DragSensitivity);
                _previousX = currentX;
            }
        }

        private void OnFingerUp(Finger finger)
        {
            if (!_isTracking || finger.index != 0) return;

            _isTracking = false;
            GameEvents.RaiseLaunchRequested();
        }

        private void OnMouseDown()
        {
            if (Touch.activeTouches.Count > 0) return;

            _isTracking = true;
            _previousX = Mouse.current.position.ReadValue().x;
        }

        private void HandleGameRestarted()
        {
            _isTracking = false;
        }

        /// <summary>Returns true if the current mouse position is over a UI element.</summary>
        private static bool IsPointerOverUI()
        {
            return EventSystem.current != null
                && EventSystem.current.IsPointerOverGameObject();
        }

        /// <summary>Returns true if the given screen position is over a UI element (touch).</summary>
        private static bool IsPointerOverUI(Vector2 screenPosition)
        {
            if (EventSystem.current == null) return false;

            PointerEventData eventData = new(EventSystem.current)
            {
                position = screenPosition
            };

            System.Collections.Generic.List<RaycastResult> results = new();
            EventSystem.current.RaycastAll(eventData, results);

            return results.Count > 0;
        }
    }
}