
 using UnityEngine;
using UnityEngine.InputSystem;
using Gidigbo.Player;
using Gidigbo.UI;

namespace Gidigbo.Interaction
{
    public class PlayerInteractor : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ThirdPersonPlayerController playerController;
        [SerializeField] private OverTheShoulderCamera shoulderCamera;
        [SerializeField] private UIManager uiManager;

        [Header("Default Settings")]
        [SerializeField] private float defaultInteractionRange = 4.0f;
        [SerializeField] private LayerMask interactableLayer;

        [Header("Door Settings")]
        [SerializeField] private string doorInteractionPrompt = "Enter / Exit";

        [Header("Zoom Settings")]
        [SerializeField] private float zoomedFov = 30f;

        private Camera _cam;
        private IInteractable _currentInteractable;
        private IInteractable _lastInteractable;
        private InspectableObject _inspectedObject;

        private DoorController _currentDoor;
        private DoorController _lastDoor;

        private float _currentActiveRange;
        private bool _isInspecting;
        private bool _isZoomed;
        private bool _isDescriptionVisible;

        private float _originalFov;
        private float _originalInspectionDistance;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            if (_cam == null) _cam = Camera.main;

            _currentActiveRange = defaultInteractionRange;

            if (playerController == null)
                playerController = FindFirstObjectByType<ThirdPersonPlayerController>();

            if (shoulderCamera == null && _cam != null)
                shoulderCamera = _cam.GetComponent<OverTheShoulderCamera>();

            if (uiManager == null)
                uiManager = FindFirstObjectByType<UIManager>();

            if (_cam != null)
                _originalFov = _cam.fieldOfView;
        }

        private void Update()
        {
            if (_isInspecting)
            {
                HandleInspectionInput();
            }

            HandleInput();

            if (_isInspecting && _inspectedObject is MapLevelSelector mapSelector)
            {
                mapSelector.HandleMapInput();
            }
            else if (!_isInspecting)
            {
                CheckForInteractables();
            }
        }

        private void HandleInspectionInput()
        {
            if (Keyboard.current == null) return;

            // Z - Zoom
            if (Keyboard.current.zKey.wasPressedThisFrame)
            {
                ToggleZoom();
            }

            // R - Read
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                ToggleRead();
            }
        }

        private void ToggleRead()
        {
            if (_inspectedObject == null) return;

            if (_isDescriptionVisible)
            {
                uiManager?.HideItemDescription();
                _isDescriptionVisible = false;
                return;
            }

            string description = _inspectedObject is LooseInspectableObject loose
                ? loose.ItemDescription
                : _inspectedObject.ItemDescription;

            uiManager?.ShowItemDescription(
                _inspectedObject.ObjectName,
                description
            );

            _isDescriptionVisible = true;
        }

        private void ToggleZoom()
        {
            if (_inspectedObject == null) return;

            _isZoomed = !_isZoomed;

            uiManager?.UpdateZoomPrompt(_isZoomed);

            if (_inspectedObject is LooseInspectableObject)
            {
                // Loose items use the main camera; zoom with FOV.
                if (_cam != null)
                {
                    _cam.fieldOfView = _isZoomed ? zoomedFov : _originalFov;
                }
                return;
            }

            // Fixed objects use the OverTheShoulderCamera inspection mode.
            float distance = _isZoomed
                ? Mathf.Max(0.5f, _originalInspectionDistance * 0.5f)
                : _originalInspectionDistance;

            shoulderCamera?.EnterInspectionMode(
                _inspectedObject.Transform,
                distance
            );
        }

        private void CheckForInteractables()
        {
            Ray ray = new Ray(_cam.transform.position, _cam.transform.forward);

            _lastInteractable = _currentInteractable;
            _lastDoor = _currentDoor;

            _currentInteractable = null;
            _currentDoor = null;

            _currentActiveRange = defaultInteractionRange;

            if (Physics.Raycast(
                ray,
                out RaycastHit hit,
                defaultInteractionRange,
                interactableLayer))
            {
                if (hit.collider.TryGetComponent<InspectableObject>(out var inspectableObj))
                {
                    _currentInteractable = inspectableObj;
                    _currentActiveRange = inspectableObj.InteractionRange;
                }
                else if (hit.collider.TryGetComponent<IInteractable>(out var genericInteractable))
                {
                    _currentInteractable = genericInteractable;
                }
                else
                {
                    _currentDoor = hit.collider.GetComponentInParent<DoorController>();
                }
            }

            if (_currentInteractable != _lastInteractable ||
                _currentDoor != _lastDoor)
            {
                _lastInteractable?.OnLookExit();

                uiManager?.HideLookPrompt();

                _currentInteractable?.OnLookEnter();

                if (_currentInteractable != null)
                {
                    uiManager?.ShowLookPrompt(
                        _currentInteractable.GetInteractionPrompt()
                    );
                }
                else if (_currentDoor != null)
                {
                    uiManager?.ShowLookPrompt(doorInteractionPrompt);
                }
            }
        }

        private void HandleInput()
        {
            bool actionPressed =
                (Keyboard.current != null &&
                 Keyboard.current.eKey.wasPressedThisFrame) ||
                (Mouse.current != null &&
                 Mouse.current.rightButton.wasPressedThisFrame);

            if (!actionPressed)
                return;

            // Door interaction.
            if (!_isInspecting && _currentDoor != null)
            {
                if (playerController != null)
                {
                    _currentDoor.Interact(playerController.transform);
                }
                return;
            }

            // Enter inspection.
            if (!_isInspecting && _currentInteractable != null)
            {
                if (_currentInteractable is InspectableObject inspectObj)
                {
                    _inspectedObject = inspectObj;
                    _isInspecting = true;
                    _isZoomed = false;
                    _isDescriptionVisible = false;
                    _originalInspectionDistance = inspectObj.InspectionZoomDistance;

                    uiManager?.HideLookPrompt();
                    playerController?.SetMovementLocked(true);

                    // Loose item inspection.
                    if (inspectObj is LooseInspectableObject looseItem)
                    {
                        shoulderCamera?.SetCameraLocked(true);

                        looseItem.OnInspectEnter();

                        uiManager?.ShowInspectionUI(false);

                        uiManager?.ShowItemDescription(
                            looseItem.ObjectName,
                            looseItem.ItemDescription
                        );

                        _isDescriptionVisible = true;
                    }
                    // Fixed object inspection.
                    else
                    {
                        inspectObj.OnInspectEnter();

                        shoulderCamera?.EnterInspectionMode(
                            inspectObj.Transform,
                            inspectObj.InspectionZoomDistance
                        );

                        if (!(inspectObj is MapLevelSelector))
                        {
                            uiManager?.ShowInspectionUI(false);
                        }

                        _isDescriptionVisible = false;
                    }
                }
            }
            // Exit inspection.
            else if (_isInspecting)
            {
                ToggleExitInspection();
            }
        }

        public void ToggleExitInspection()
        {
            if (_inspectedObject != null)
            {
                _inspectedObject.OnInspectExit();
            }

            if (_inspectedObject is LooseInspectableObject)
            {
                shoulderCamera?.SetCameraLocked(false);
            }
            else
            {
                shoulderCamera?.ExitInspectionMode();
            }

            // Restore camera FOV in case loose item was zoomed.
            if (_cam != null)
                _cam.fieldOfView = _originalFov;

            _isInspecting = false;
            _inspectedObject = null;
            _isZoomed = false;
            _isDescriptionVisible = false;

            uiManager?.HideInspectionUI();
            playerController?.SetMovementLocked(false);

            _currentInteractable = null;
        }

        private void OnDrawGizmos()
        {
            if (_cam == null) _cam = Camera.main;
            if (_cam == null || _isInspecting) return;

            Gizmos.color =
                _currentInteractable != null || _currentDoor != null
                ? Color.green
                : Color.red;

            Gizmos.DrawRay(
                _cam.transform.position,
                _cam.transform.forward * _currentActiveRange
            );
        }
    }
}