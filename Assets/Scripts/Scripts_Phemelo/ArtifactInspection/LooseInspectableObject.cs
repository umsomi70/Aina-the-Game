using UnityEngine;
using UnityEngine.InputSystem;

namespace Gidigbo.Interaction
{
    public class LooseInspectableObject : InspectableObject
    {
        [Header("Loose Item Inspection")]
        [SerializeField] private float holdDistance = 1.2f;
        [SerializeField] private float horizontalOffset = -0.2f;
        [SerializeField] private float verticalOffset = -0.1f;

        [Header("Rotation Settings")]
        [SerializeField] private float rotationSensitivity = 0.3f;

        [Header("Transition Settings")]
        [SerializeField] private float transitionSpeed = 12f;

        private Camera _inspectionCamera;

        private Transform _originalParent;
        private Vector3 _originalLocalPosition;
        private Quaternion _originalLocalRotation;

        private Quaternion _inspectionRotation;

        private bool _isBeingInspected;

        private Rigidbody _rigidbody;
        private bool _originalKinematic;
        private bool _originalUseGravity;

        [Header("Artefact Information")]
        [SerializeField, TextArea(5, 15)]
        private string itemDescription;

        public string ItemDescription => itemDescription;

        protected override void Awake()
        {
            base.Awake();

            _rigidbody = GetComponent<Rigidbody>();
        }

        public override void OnInspectEnter()
        {
            _inspectionCamera = Camera.main;

            if (_inspectionCamera == null)
            {
                Debug.LogError("Inspection camera not found.");
                return;
            }

            // store the object's original transform.
            _originalParent = transform.parent;
            _originalLocalPosition = transform.localPosition;
            _originalLocalRotation = transform.localRotation;

            _inspectionRotation = transform.rotation;

            // all physics disabled while inspecting.
            if (_rigidbody != null)
            {
                _originalKinematic = _rigidbody.isKinematic;
                _originalUseGravity = _rigidbody.useGravity;

                _rigidbody.isKinematic = true;
                _rigidbody.useGravity = false;
            }

            // remove the interaction highlight.
            OnLookExit();

            _isBeingInspected = true;
        }

        private void LateUpdate()
        {
            if (!_isBeingInspected || _inspectionCamera == null)
                return;

            HandleInspectionRotation();
            UpdateInspectionPosition();
        }

        private void UpdateInspectionPosition()
        {
            Transform cam = _inspectionCamera.transform;

            Vector3 targetPosition =
                cam.position +
                cam.forward * holdDistance +
                cam.right * horizontalOffset +
                cam.up * verticalOffset;

            float blend = 1f - Mathf.Exp(-transitionSpeed * Time.deltaTime);

            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                blend
            );

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                _inspectionRotation,
                blend
            );
        }

        private void HandleInspectionRotation()
        {
            if (Mouse.current == null)
                return;

            // mouse rotation
            Vector2 mouseDelta =
                Mouse.current.delta.ReadValue();

            Transform cam = _inspectionCamera.transform;

            Quaternion horizontalRotation =
                Quaternion.AngleAxis(
                    -mouseDelta.x * rotationSensitivity,
                    cam.up
                );

            Quaternion verticalRotation =
                Quaternion.AngleAxis(
                    mouseDelta.y * rotationSensitivity,
                    cam.right
                );

            _inspectionRotation =
                horizontalRotation *
                verticalRotation *
                _inspectionRotation;
        }

        public override void OnInspectExit()
        {
            _isBeingInspected = false;

            // return the object to its original transform.
            transform.SetParent(_originalParent);

            transform.localPosition =
                _originalLocalPosition;

            transform.localRotation =
                _originalLocalRotation;

            // restore all physics settings.
            if (_rigidbody != null)
            {
                _rigidbody.isKinematic = _originalKinematic;
                _rigidbody.useGravity = _originalUseGravity;
            }

            _inspectionCamera = null;
        }
    }
}