using UnityEngine.InputSystem;
using DynamicSquad.RTS.Inputs;
using UnityEngine;
using System;

namespace DynamicSquad.RTS.Player
{
    [CreateAssetMenu(fileName = "InputReader", menuName = "DynamicSquad/InputReader")]
    public class InputReader : ScriptableObject, InputActions.IPlayerActions
    {
        // Events
        public event Action<bool> ZoomEvent;
        public event Action RotateLeftEvent;
        public event Action RotateRightEvent;

        // Properties
        public Vector2 MovementValue { get; private set; } = Vector2.zero;
        public Vector2 MousePosition { get; private set; } = Vector2.zero;

        private InputActions _inputActions;

        private void OnEnable()
        {
            _inputActions ??= new InputActions();
            _inputActions.Player.SetCallbacks(this);
            _inputActions.Player.Enable();
        }

        private void OnDisable()
        {
            _inputActions.Player.Disable();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            MovementValue = context.ReadValue<Vector2>();
        }

        public void OnMousePan(InputAction.CallbackContext context)
        {
            MousePosition = context.ReadValue<Vector2>();
        }

        public void OnZoomIn(InputAction.CallbackContext context)
        {
            if (!context.performed)
            {
                return;
            }

            ZoomEvent?.Invoke(true);
        }

        public void OnZoomOut(InputAction.CallbackContext context)
        {
            if (!context.performed)
            {
                return;
            }

            ZoomEvent?.Invoke(false);
        }

        public void OnRotateLeft(InputAction.CallbackContext context)
        {
            if (!context.performed)
            {
                return;
            }

            RotateLeftEvent?.Invoke();
        }

        public void OnRotateRight(InputAction.CallbackContext context)
        {
            if (!context.performed)
            {
                return;
            }

            RotateRightEvent?.Invoke();
        }
    }
}