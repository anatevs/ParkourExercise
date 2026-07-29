using Assets.Input;
using System;
using UnityEngine;

namespace Gameplay
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CapsuleCollider))]
    public class PlayerController : MonoBehaviour
    {
        public event Action<Vector3, GroundSlopeState> OnSlopeChanged;

        public MoveState CurrentStateType { get => _currentStateType; set => _currentStateType = value; }

        public IPlayerState CurrentState { get => _currentState; set => _currentState = value; }

        public Vector3 VelocityChange { get => _velocityChange; set => _velocityChange = value; }

        public bool JumpForced { get => _jumpForced; set => _jumpForced = value; }

        public int JumpCount { get => _jumpCount; set => _jumpCount = value; }

        public float DownCastAddSquat { get; set; }

        public PlayerControllerConfig Config => _config;

        public Rigidbody Rb => _rb;
        public CapsuleCollider Collider => _collider;
        public PlayerRotation Rotation => _rotation;
        public InputHandler Input => _input;
        public Vector3 InputMoveRelative => transform.TransformVector(_input.Move);
        public PlayerDash PlayerDash => _dashComponent;
        public float CastRadius => _castRadius;

        [SerializeField]
        private InputHandler _input;

        [SerializeField]
        private PlayerControllerConfig _config;

        [SerializeField]
        private WallRunConfig _wallRunConfig;

        [SerializeField]
        private PlayerRotation _rotation;

        private Rigidbody _rb;

        private CapsuleCollider _collider;

        private PlayerDash _dashComponent;

        private float _castRadius;

        private bool _jumpForced = false;

        private int _jumpCount = 0;

        private Vector3 _velocityChange = Vector3.zero;

        private Vector3 _castSphereCenterShift;

        private Vector3 _downCastDir;

        private float _groundDrag;

        private float _groundCastDistance;

        private float _currentSlopeCos = 0f;

        private Vector3 _slopeNormal = Vector3.up;

        private readonly float _compareTolerance = 0.001f;

        private MoveState _currentStateType = MoveState.Ground;

        private IPlayerState _currentState = null;

        private void Awake()
        {
            _config.Init();

            _rb = GetComponent<Rigidbody>();

            _collider = GetComponent<CapsuleCollider>();

            _dashComponent = new PlayerDash(this);

            _castRadius = _collider.bounds.size.x / 2 * _config.CastRaduisMultiplier;

            _castSphereCenterShift = Vector3.up * (_castRadius + _config.DownCastYShift);

            _downCastDir = Vector3.down;

            _groundDrag = _rb.drag;

            DownCastAddSquat = 0f;

            ChangeState(new GroundState(this, _input, _config, Vector3.up, GroundSlopeState.Horizontally));
        }

        private void OnEnable()
        {
            _input.OnJupmed += Jump;
            _input.OnDash += _dashComponent.Dash;
        }

        private void OnDisable()
        {
            _input.OnJupmed -= Jump;
            _input.OnDash -= _dashComponent.Dash;

            _currentState?.Exit();
        }

        private void FixedUpdate()
        {
            _currentState?.FixedUpdate();

            _rb.AddForce(_velocityChange, ForceMode.VelocityChange);

            //Debug.DrawRay(transform.position, _velocityChange, Color.magenta, 20);


            if (!_jumpForced && _currentStateType != MoveState.WallRun) //ground check
            {
                _groundCastDistance = 
                    Mathf.Abs(_rb.velocity.y) * Time.fixedDeltaTime
                    + _config.DownCastDistanceAdd + _config.DownCastYShift + DownCastAddSquat;

                var bottomPoint = transform.position;
                bottomPoint.y += _collider.center.y - _collider.height / 2;

                bool isDownHit = Physics.SphereCast(bottomPoint + _castSphereCenterShift, _castRadius,
                    _downCastDir, out RaycastHit downHit, _groundCastDistance, _config.GroundedLayers);

                //Debug.DrawRay(bottomPoint + Vector3.up * _config.DownCastYShift,
                //_downCastDir.normalized * _groundCastDistance,
                //Color.blue, 60f);

                if (isDownHit)
                {
                    HandleGroundHit(downHit);
                }
                else if (_currentStateType != MoveState.Jump)
                {
                    ChangeState(new JumpState(this, _config.Jump, _config.WallRun, false));
                }
            }
        }

        public void UpdateVelocityChange(float speed, Vector3 moveDir)
        {
            _velocityChange = Vector3.Lerp(_velocityChange, speed * Time.fixedDeltaTime * moveDir, _config.VelocityLerpCoef);
        }

        private void HandleGroundHit(RaycastHit hit)
        {
            _rb.drag = _groundDrag;
            _jumpCount = 0;

            var prevSlopeCos = _currentSlopeCos;

            _currentSlopeCos = -Vector3.Dot(Vector3.down, hit.normal);

            _slopeNormal = hit.normal;

            var newSlopeState = GroundSlopeState.Horizontally;

            if (_currentSlopeCos <= _config.SlopeCos && _currentSlopeCos > _config.SlideCos)
            {
                newSlopeState = GroundSlopeState.EasySlope;
            }
            else if (_currentSlopeCos <= _config.SlideCos && _currentSlopeCos > _config.WallCos)
            {
                newSlopeState = GroundSlopeState.Sliding;
            }
            else if (Mathf.Abs(_currentSlopeCos - _config.HorizonCos) <= _compareTolerance && _currentSlopeCos > _config.SlopeCos)
            {
                newSlopeState = GroundSlopeState.Horizontally;
                _slopeNormal = Vector3.up;
            }


            if (_currentStateType != MoveState.Ground)
            {
                ChangeState(new GroundState(this, _input, _config, _slopeNormal, newSlopeState));
            }
            else if (_currentSlopeCos != prevSlopeCos)
            {
                OnSlopeChanged?.Invoke(_slopeNormal, newSlopeState);
            }
        }

        public void ChangeState(IPlayerState newState)
        {
            //Debug.Log($"change state from {_currentState.GetType()} to {newState.GetType()}");

            _currentState?.Exit();

            _currentState = newState;

            _currentState?.Enter();
        }

        private void Jump()
        {
            if (CanJump())
            {
                ChangeState(new JumpState(this, _config.Jump, _config.WallRun, true));
            }
        }

        private bool CanJump()
        {
            return ((_currentState is GroundState state && state.CanStand)
                || (_jumpCount > 0 && _jumpCount < _config.Jump.MaxJumps));
        }
    }
}