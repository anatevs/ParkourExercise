using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Input
{
    public class InputHandler : MonoBehaviour
    {
        public event Action OnJupmed;

        public event Action OnSquat;

        public event Action OnDash;
        public Vector3 Move => _move;

        public Vector2 LookAngle => _look;

        public bool IsRun => _isRun;
        public bool ZeroMove => _move.x == 0 && _move.z == 0;

        [SerializeField]
        private float _mouseSensitivity = 100f;

        private Vector3 _move;

        private Vector2 _look;

        private bool _isRun;

        private PlayerActions _inputActions;

        private Vector2 _inputMove;

        private void Awake()
        {
            _inputActions = new PlayerActions();
        }

        private void OnEnable()
        {
            _inputActions.Enable();

            _inputActions.Game.Jump.performed += HandleJump;

            _inputActions.Game.Squat.performed += HandleSquat;

            _inputActions.Game.Dash.performed += HandleDash;
        }

        private void OnDisable()
        {
            _inputActions.Game.Jump.performed -= HandleJump;

            _inputActions.Game.Squat.performed -= HandleSquat;

            _inputActions.Game.Dash.performed -= HandleDash;

            _inputActions.Disable();
        }

        private void Update()
        {
            _inputMove = _inputActions.Game.Move.ReadValue<Vector2>();

            _move.x = _inputMove.x;
            _move.z = _inputMove.y;

            _move = _move.normalized;

            _look = _inputActions.Game.Look.ReadValue<Vector2>()
                * _mouseSensitivity * Time.deltaTime;

            _isRun = _inputActions.Game.Run.IsPressed();
        }

        private void HandleJump(InputAction.CallbackContext context)
        {
            OnJupmed?.Invoke();
        }

        private void HandleSquat(InputAction.CallbackContext context)
        {
            OnSquat?.Invoke();
        }

        private void HandleDash(InputAction.CallbackContext context)
        {
            OnDash?.Invoke();
        }
    }
}