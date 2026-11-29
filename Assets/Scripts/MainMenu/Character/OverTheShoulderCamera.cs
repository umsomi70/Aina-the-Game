using UnityEngine;
using UnityEngine.InputSystem;

namespace Gidigbo.Player
{
    public class OverTheShoulderCamera : MonoBehaviour
    {
        [Header("Target Settings")]
        public Transform target;

        [Header("Offsets & Distance")]
        public float sideOffset = 0.65f;
        public float verticalOffset = 1.65f;
        public float distance = 2.8f;

        [Header("Look Settings")]
        public float mouseSensitivity = 2.0f;
        public float rotationSmoothTime = 0.02f;
        public float followSmoothTime = 0.06f;
        public float minYAngle = -35f;
        public float maxYAngle = 60f;

        [Header("Collision")]
        public LayerMask obstacleLayers;
        public float cameraRadius = 0.2f;
        public float collisionPadding = 0.05f;
        public float collisionRecoverySpeed = 8f;

        [Header("Inspection Settings")]
        public float inspectionSensitivity = 0.6f;
        public float minInspectZoom = 0.8f;
        public float maxInspectZoom = 4f;
        public float inspectionZoomSpeed = 0.2f;
        public float inspectionTransitionTime = 0.15f;

        private float _targetYaw;
        private float _targetPitch;

        private float _currentYaw;
        private float _currentPitch;

        private float _yawVelocity;
        private float _pitchVelocity;

        private Vector3 _currentPivot;
        private Vector3 _pivotVelocity;

        private float _currentDistance;
        private float _currentSideOffset;

        private bool _isInspecting;
        private Transform _inspectTarget;
        private float _currentInspectZoom;

        private float _savedYaw;
        private float _savedPitch;

        private bool _isCameraLocked;

        [Header("Inspection Backdrop")]
        [SerializeField] private GameObject inspectionBackdrop;

        private void Start()
        {
            if (inspectionBackdrop != null)
            {
                inspectionBackdrop.SetActive(false);
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            Vector3 euler = transform.eulerAngles;

            _targetYaw = _currentYaw = euler.y;

            float pitch = Mathf.DeltaAngle(0f, euler.x);

            _targetPitch = _currentPitch =
                Mathf.Clamp(pitch, minYAngle, maxYAngle);

            _currentDistance = distance;
            _currentSideOffset = sideOffset;

            if (target != null)
            {
                _currentPivot =
                    target.position + Vector3.up * verticalOffset;
            }
        }

        private void LateUpdate()
        {
            if (target == null || _isCameraLocked)
                return;

            HandleCameraInput();
            UpdateRotation();
            UpdateCameraPosition();
        }

        private void HandleCameraInput()
        {
            if (Mouse.current == null) return;

            Vector2 mouseDelta =
                Mouse.current.delta.ReadValue();

            float sensitivity = _isInspecting
                ? inspectionSensitivity
                : mouseSensitivity;

            _targetYaw += mouseDelta.x * sensitivity * 0.1f;
            _targetPitch -= mouseDelta.y * sensitivity * 0.1f;

            if (_isInspecting)
            {
                _targetPitch = Mathf.Clamp(
                    _targetPitch, -45f, 45f
                );

                float scroll =
                    Mouse.current.scroll.ReadValue().y;

                if (scroll != 0f)
                {
                    _currentInspectZoom -=
                        Mathf.Sign(scroll) * inspectionZoomSpeed;

                    _currentInspectZoom = Mathf.Clamp(
                        _currentInspectZoom,
                        minInspectZoom,
                        maxInspectZoom
                    );
                }
            }
            else
            {
                _targetPitch = Mathf.Clamp(
                    _targetPitch,
                    minYAngle,
                    maxYAngle
                );
            }
        }

        private void UpdateRotation()
        {
            _currentYaw = Mathf.SmoothDampAngle(
                _currentYaw,
                _targetYaw,
                ref _yawVelocity,
                rotationSmoothTime
            );

            _currentPitch = Mathf.SmoothDampAngle(
                _currentPitch,
                _targetPitch,
                ref _pitchVelocity,
                rotationSmoothTime
            );
        }

        private void UpdateCameraPosition()
        {
            Quaternion yawRotation =
                Quaternion.Euler(0f, _currentYaw, 0f);

            Quaternion cameraRotation =
                Quaternion.Euler(
                    _currentPitch,
                    _currentYaw,
                    0f
                );

            Vector3 desiredPivot;
            float desiredDistance;
            float desiredSideOffset;

            // Determine whether the camera should follow
            // the player or an inspected object.
            if (_isInspecting && _inspectTarget != null)
            {
                desiredPivot = _inspectTarget.position;
                desiredDistance = _currentInspectZoom;
                desiredSideOffset = 0f;
            }
            else
            {
                desiredPivot =
                    target.position + Vector3.up * verticalOffset;

                desiredDistance = distance;
                desiredSideOffset = sideOffset;
            }

            float smoothTime = _isInspecting
                ? inspectionTransitionTime
                : followSmoothTime;

            // This smooths the piviot of the follow instead of
            // smoothing the entire camera position.
            _currentPivot = Vector3.SmoothDamp(
                _currentPivot,
                desiredPivot,
                ref _pivotVelocity,
                smoothTime
            );

            _currentSideOffset = Mathf.Lerp(
                _currentSideOffset,
                desiredSideOffset,
                1f - Mathf.Exp(-12f * Time.deltaTime)
            );

            // Shoulder offset follows horizontal rotation.
            Vector3 shoulderPivot = _currentPivot + yawRotation * Vector3.right * _currentSideOffset;

            Vector3 cameraDirection =-(cameraRotation * Vector3.forward);

            float allowedDistance = desiredDistance;

            // Camera collision during exploration.
            if (!_isInspecting)
            {
                if (Physics.SphereCast(
                    shoulderPivot,
                    cameraRadius,
                    cameraDirection,
                    out RaycastHit hit,
                    desiredDistance,
                    obstacleLayers,
                    QueryTriggerInteraction.Ignore))
                {
                    allowedDistance = Mathf.Max(
                        0f,
                        hit.distance - collisionPadding
                    );
                }
            }

            // Immediately move closer when obstructed.
            if (!_isInspecting &&
                allowedDistance < _currentDistance)
            {
                _currentDistance = allowedDistance;
            }
            else
            {
                // Smoothly recover the camera distance.
                _currentDistance = Mathf.Lerp(
                    _currentDistance,
                    allowedDistance,
                    1f - Mathf.Exp(
                        -collisionRecoverySpeed * Time.deltaTime
                    )
                );
            }

            // Apply the final camera position and rotation.
            transform.position =
                shoulderPivot +
                cameraDirection * _currentDistance;

            transform.rotation = cameraRotation;
        }

        public void EnterInspectionMode(
            Transform inspectTarget,
            float zoomDistance)
        {
            // Save the exploration camera orientation.
            _savedYaw = _targetYaw;
            _savedPitch = _targetPitch;

            _isInspecting = true;
            _inspectTarget = inspectTarget;

            _currentInspectZoom = Mathf.Clamp(
                zoomDistance,
                minInspectZoom,
                maxInspectZoom
            );
        }

        public void ExitInspectionMode()
        {
            _isInspecting = false;
            _inspectTarget = null;

            // Go back to exploration camera orientation.
            _targetYaw = _savedYaw;
            _targetPitch = Mathf.Clamp(
                _savedPitch,
                minYAngle,
                maxYAngle
            );
        }

        public Quaternion GetHorizontalRotation()
        {
            return Quaternion.Euler(
                0f, _currentYaw, 0f
            );
        }

        public void SetCameraLocked(bool locked)
        {
            _isCameraLocked = locked;

            if (inspectionBackdrop != null)
            {
                inspectionBackdrop.SetActive(locked);
            }
        }
    }
}