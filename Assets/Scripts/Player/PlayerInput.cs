using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using DynamicSquad.RTS.Units;

namespace DynamicSquad.RTS.Player
{
    public class PlayerInput : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InputReader _inputReader;
        [SerializeField] private Rigidbody _cameraTarget;
        [SerializeField] private CinemachineCamera _cinemachineCamera;
        [SerializeField] private CameraConfig _cameraConfig;
        [SerializeField] private LayerMask _selectableUnitsLayers;
        [SerializeField] private LayerMask _selectableFloorLayers;
        [SerializeField] private RectTransform _selectionBox;

        private CinemachineFollow _cinemachineFollow;
        private bool _isZoomingIn;
        private float _zoomStartTime;
        private Vector3 _startFollowOffset;
        private float _rotationStartTime;
        private Vector3 _targetRotation;
        private int _currentRotationIndex = 0;
        private ISelectable _currentSelected;
        private Vector2 _startingMousePosition;

        private void Awake()
        {
            if (!_cinemachineCamera.TryGetComponent(out _cinemachineFollow))
            {
                Debug.LogError("CinemachineFollow component not found on the CinemachineCamera.");
            }

            _startFollowOffset = _cinemachineFollow.FollowOffset;
        }

        private void Start()
        {
            _inputReader.ZoomEvent += HandleZoomEvent;
            _inputReader.RotateLeftEvent += HandleRotateLeftEvent;
            _inputReader.RotateRightEvent += HandleRotateRightEvent;

            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;

            _targetRotation = new Vector3(
               _cameraConfig.RotationValues[_currentRotationIndex].x,
               _cinemachineFollow.FollowOffset.y,
               _cameraConfig.RotationValues[_currentRotationIndex].y
           );
        }

        private void OnDestroy()
        {
            _inputReader.ZoomEvent -= HandleZoomEvent;
            _inputReader.RotateLeftEvent -= HandleRotateLeftEvent;
            _inputReader.RotateRightEvent -= HandleRotateRightEvent;
        }

        private void Update()
        {
            HandlePanning();
            HandleRotation();
            HandleZooming();
            HandleLeftClick();
            HandleRightClick();
            HandleDragSelect();
        }

        private void HandlePanning()
        {
            Vector3 forward = Camera.main.transform.forward;
            forward.y = 0;

            Vector3 right = Camera.main.transform.right;
            right.y = 0;

            forward.Normalize();
            right.Normalize();

            Vector2 movementAmount = GetKeyboardMovementAmount();
            movementAmount += GetMouseMovementAmount();

            Vector3 panDirection = forward * movementAmount.y + right * movementAmount.x;

            _cameraTarget.linearVelocity = panDirection;
        }

        private Vector2 GetKeyboardMovementAmount()
        {
            Vector2 movementAmount = _inputReader.MovementValue;
            return movementAmount * _cameraConfig.KeyboardPanSpeed;
        }

        private Vector2 GetMouseMovementAmount()
        {
            if (!_cameraConfig.EnableEdgePanning)
            {
                return Vector2.zero;
            }

            Vector2 mousePosition = _inputReader.MousePosition;
            Vector2 movementAmount = Vector2.zero;

            if (mousePosition.x <= _cameraConfig.EdgePanSize)
            {
                movementAmount.x -= 1;
            }
            else if (mousePosition.x > Screen.width - _cameraConfig.EdgePanSize)
            {
                movementAmount.x += 1;
            }

            if (mousePosition.y < _cameraConfig.EdgePanSize)
            {
                movementAmount.y -= 1;
            }
            else if (mousePosition.y >= Screen.height - _cameraConfig.EdgePanSize)
            {
                movementAmount.y += 1;
            }

            return movementAmount * _cameraConfig.MousePanSpeed;
        }

        private void HandleZooming()
        {
            float zoomTime = Mathf.Clamp01((Time.time - _zoomStartTime) * _cameraConfig.ZoomSpeed);
            Vector3 targetFollowOffset;

            if (_isZoomingIn)
            {
                targetFollowOffset = new Vector3(
                    _cinemachineFollow.FollowOffset.x,
                    _cameraConfig.MinZoomDistance,
                    _cinemachineFollow.FollowOffset.z
                );
            }
            else
            {
                targetFollowOffset = new Vector3(
                    _cinemachineFollow.FollowOffset.x,
                    _startFollowOffset.y,
                    _cinemachineFollow.FollowOffset.z
                );
            }

            _cinemachineFollow.FollowOffset = Vector3.Slerp(
                _cinemachineFollow.FollowOffset,
                targetFollowOffset,
                zoomTime
            );
        }

        private void HandleZoomEvent(bool isZoomingIn)
        {
            _isZoomingIn = isZoomingIn;
            _zoomStartTime = Time.time;
        }

        private void HandleRotateRightEvent()
        {
            _rotationStartTime = Time.time;
            _currentRotationIndex = (_currentRotationIndex + 1) % _cameraConfig.RotationValues.Length;

            _targetRotation = new Vector3(
                _cameraConfig.RotationValues[_currentRotationIndex].x,
                _cinemachineFollow.FollowOffset.y,
                _cameraConfig.RotationValues[_currentRotationIndex].y
            );
        }

        private void HandleRotateLeftEvent()
        {
            _rotationStartTime = Time.time;
            _currentRotationIndex = (_currentRotationIndex - 1 + _cameraConfig.RotationValues.Length) % _cameraConfig.RotationValues.Length;

            _targetRotation = new Vector3(
                _cameraConfig.RotationValues[_currentRotationIndex].x,
                _cinemachineFollow.FollowOffset.y,
                _cameraConfig.RotationValues[_currentRotationIndex].y
            );
        }

        private void HandleRotation()
        {
            if (_targetRotation == Vector3.zero)
            {
                return;
            }

            float rotationTime = Mathf.Clamp01((Time.time - _rotationStartTime) * _cameraConfig.RotationSpeed);
            _cinemachineFollow.FollowOffset = Vector3.Slerp(
                _cinemachineFollow.FollowOffset,
                _targetRotation,
                rotationTime
            );
        }

        private void HandleLeftClick()
        {
            if (!Mouse.current.leftButton.wasPressedThisFrame)
            {
                return;
            }

            _currentSelected?.Deselect();
            _currentSelected = null;

            if (Physics.Raycast(Camera.main.ScreenPointToRay(_inputReader.MousePosition), out RaycastHit hit, float.MaxValue, _selectableUnitsLayers)
                && hit.collider.TryGetComponent(out ISelectable selectable))
            {
                selectable.Select();
                _currentSelected = selectable;
            }
        }

        private void HandleRightClick()
        {
            if (_currentSelected == null || _currentSelected is not IMoveable moveable)
            {
                return;
            }

            if (!Mouse.current.rightButton.wasPressedThisFrame)
            {
                return;
            }

            if (Physics.Raycast(Camera.main.ScreenPointToRay(_inputReader.MousePosition), out RaycastHit hit, float.MaxValue, _selectableFloorLayers))
            {
                moveable.MoveTo(hit.point);
            }
        }


        private void HandleDragSelect()
        {
            if (_selectionBox == null)
            {
                return;
            }

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                _selectionBox.gameObject.SetActive(true);
                _startingMousePosition = _inputReader.MousePosition;
            }
            else if (Mouse.current.leftButton.isPressed && !Mouse.current.leftButton.wasPressedThisFrame)
            {
                ResizeSelectionBox();
            }
            else if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                _selectionBox.gameObject.SetActive(false);
            }
        }

        private void ResizeSelectionBox()
        {
            float width = _inputReader.MousePosition.x - _startingMousePosition.x;
            float height = _inputReader.MousePosition.y - _startingMousePosition.y;

            _selectionBox.anchoredPosition = _startingMousePosition + new Vector2(width, height) / 2;
            _selectionBox.sizeDelta = new Vector2(Mathf.Abs(width), Mathf.Abs(height));
        }
    }
}
