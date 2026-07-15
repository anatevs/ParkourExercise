using Assets.Input;
using System.Collections;
using UnityEngine;

namespace Gameplay
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField]
        private InputHandler _input;

        [SerializeField]
        private PlayerControllerConfig _config;

        [SerializeField]
        private WallRunConfig _wallRunConfig;

        [SerializeField]
        private PlayerView _playerView;

        private Rigidbody _rb;

        private Collider _collider;

        private float _castRadius;

        //private bool _isGrounded = true;

        //private bool _onEasySlope = false;

        //private bool _onSliding = false;

        private bool _zeroInputMove = true;

        private bool _jumpForced = false;

        private int _jumpCount = 0;

        private bool _jumpStarted = false;

        private float _currentSpeed;

        private Vector3 _velocityChange = Vector3.zero;

        private Vector3 _castSphereCenterShift;

        private Vector3 _downCastDir;

        private Vector3 _slideDir;

        private float _groundDrag;

        private float _groundCastDistance;

        private readonly float _castDistanceAdd = 0.1f;

        private readonly float _castYShift = 0.2f;

        private readonly float _velocityLerpCoef = 0.9f;

        private float _currentSlopeCos = 0f;

        private Vector3 _slopeNormal = Vector3.up;

        private float _slopeCos;

        private float _slideCos;

        private float _wallCos;

        private float _compareTolerance = 0.001f;

        private float _horizonCos = 1f;

        private MoveState _currentState = MoveState.Idle;

        private GroundState _currentGround = GroundState.Horizontally;

        //wall
        private Vector3 _wallNormal;
        private Vector3 _wallMoveDirection;
        private float _wallForwardSign;


        private void Awake()
        {
            _config.Init();

            _wallRunConfig.Init();

            _rb = GetComponent<Rigidbody>();

            _currentSpeed = _config.WalkSpeed;

            _collider = GetComponent<Collider>();

            _castRadius = _collider.bounds.size.x / 2 * _config.CastRaduisMultiplier;

            _castSphereCenterShift = Vector3.up * (_castRadius + _castYShift);

            _groundDrag = _rb.drag;

            _slopeCos = Mathf.Cos(_config.SlopeAngle * Mathf.Deg2Rad);
            _slideCos = Mathf.Cos(_config.SlideAngle * Mathf.Deg2Rad);
            _wallCos = Mathf.Cos(_config.WallAngle * Mathf.Deg2Rad);
        }

        private void OnEnable()
        {
            _input.OnJupmed += Jump;
        }

        private void OnDisable()
        {
            _input.OnJupmed -= Jump;
        }

        private void Update()
        {
            _currentSpeed = _input.IsRun ? _config.RunSpeed : _config.WalkSpeed;

            _zeroInputMove = _input.Move.x == 0 && _input.Move.z == 0;
        }

        private void FixedUpdate()
        {
            if ((_currentGround != GroundState.None) && _zeroInputMove)
            {
                _currentState = MoveState.Idle;
            }

            _rb.isKinematic = (_currentGround == GroundState.EasySlope) && _zeroInputMove;


            if (_jumpForced && _currentState != MoveState.WallRun) //check wall
            {
                var castPoint = transform.position;
                castPoint.y = _wallRunConfig.CheckHeihgt;

                if (Physics.Raycast(castPoint, transform.right, out var hit,
                    _wallRunConfig.CheckDistance, _wallRunConfig.WallMask)
                    ||
                    Physics.Raycast(castPoint, transform.right * -1, out hit,
                    _wallRunConfig.CheckDistance, _wallRunConfig.WallMask))
                {
                    _currentState = MoveState.WallRun;

                    _wallNormal = hit.normal;

                    var rotSign = -Vector3.Dot(transform.right, _wallNormal);
                    var normalRightSign = -Vector3.Dot(Vector3.right, _wallNormal);
                    _wallForwardSign = rotSign * normalRightSign;

                    _velocityChange = Vector3.zero;


                    _rb.useGravity = false;
                    _rb.velocity = Vector3.zero;
                    _rb.angularVelocity = Vector3.zero;

                    _playerView.ApplySideRotation(rotSign * _config.WallRunZRot);

                    _jumpForced = false;

                    StartCoroutine(WallRunCoroutine());
                }

                //if (Physics.Raycast(castPoint, _rb.velocity, out var hit,
                //    _wallRunConfig.CheckDistance, _wallRunConfig.WallMask))
                //{
                //    _currentState = MoveState.WallRun;

                //    var localRight = Vector3.Cross(_rb.velocity, Vector3.up).normalized;

                //    var rotSign = Vector3.Dot(localRight, hit.normal);

                //    _rb.useGravity = false;
                //    _rb.velocity = Vector3.zero;
                //    _rb.angularVelocity = Vector3.zero;

                //    _playerView.ApplySideRotation(rotSign * _config.WallRunZRot);

                //    StartCoroutine(WallRunCoroutine());
                //}
            }



            //need to change _jumpForced for wall run case: now it always in jump forced!!!!!!!!!!!!!!!!!!!!!!!!!!

            if (_jumpForced && _rb.velocity.y < 0 && !_jumpStarted)
            {
                _jumpForced = false;
            }


            if (_currentState == MoveState.WallRun)
            {
                _wallMoveDirection = Vector3.ProjectOnPlane(_input.Move, _wallNormal).normalized * _wallForwardSign;

                Debug.DrawRay(transform.position, _wallMoveDirection, Color.yellow, 10);

                UpdateVelocityChange(_wallRunConfig.MoveSpeed, _wallMoveDirection);
                //_velocityChange = Vector3.Lerp(_velocityChange, _wallRunConfig.MoveSpeed * Time.fixedDeltaTime * _wallMoveDirection, _velocityLerpCoef);

                _rb.AddForce(_velocityChange, ForceMode.VelocityChange);
            }
            else
            {
                if (_currentGround == GroundState.EasySlope)
                {
                    var slopeDir = Vector3.ProjectOnPlane(_input.Move, _slopeNormal);
                    UpdateVelocityChange(_currentSpeed, slopeDir);
                    //_velocityChange = Vector3.Lerp(_velocityChange, _currentSpeed * Time.fixedDeltaTime * slopeDir, _velocityLerpCoef);
                }
                else if (_currentGround == GroundState.Sliding)
                {
                    UpdateVelocityChange(_config.SlideSpeed, _slideDir);
                    //_velocityChange = Vector3.Lerp(_velocityChange, _config.SlideSpeed * Time.fixedDeltaTime * _slideDir, _velocityLerpCoef);
                }
                else
                {
                    UpdateVelocityChange(_currentSpeed, _input.Move);
                    //_velocityChange = Vector3.Lerp(_velocityChange, _currentSpeed * Time.fixedDeltaTime * _input.Move, _velocityLerpCoef);
                }

                _rb.AddRelativeForce(_velocityChange, ForceMode.VelocityChange);
            }

            if (_jumpStarted)
            {
                _jumpForced = true;

                _rb.isKinematic = false;
                _rb.AddForce(_config.Jump.JumpVelocity, ForceMode.VelocityChange);
                _rb.drag = 0;
            }



            //in case for in air check...
            //if (_currentGround != GroundState.None)
            //{
            //}

            //case for grounded on slope without jump (y>0 or frwd raycast)
            //if (_rb.velocity.y >= 0 && _isGrounded)
            //{

            //}




            if (!_jumpForced) //ground check
            {
                _groundCastDistance = 
                    Mathf.Abs(_rb.velocity.y) * Time.fixedDeltaTime
                    + _castDistanceAdd + _castYShift;

                _downCastDir = Vector3.down;

                bool isDownHit = Physics.SphereCast(transform.position + _castSphereCenterShift, _castRadius,
                    _downCastDir, out RaycastHit downHit, _groundCastDistance, _config.GroundedLayers);

                Debug.DrawRay(transform.position + Vector3.up * _castYShift,
                _downCastDir.normalized * _groundCastDistance,
                Color.blue, 60f);

                if (isDownHit)
                {
                    HandleGroundHit(downHit);
                }
                else
                {
                    _currentGround = GroundState.None;
                }
            }

            if (_currentGround == GroundState.None && _currentState != MoveState.WallRun)
            {
                _rb.AddForce(_config.Jump.FallAcceleration * Time.fixedDeltaTime,
                    ForceMode.VelocityChange);
            }

            _jumpStarted = false;


            if (_currentState == MoveState.WallRun)
                Debug.Log(_rb.velocity);
        }

        private void UpdateVelocityChange(float speed, Vector3 moveDir)
        {
            _velocityChange = Vector3.Lerp(_velocityChange, speed * Time.fixedDeltaTime * moveDir, _velocityLerpCoef);
        }

        private void HandleGroundHit(RaycastHit hit)
        {
            _currentGround = GroundState.Horizontally;

            _rb.drag = _groundDrag;
            _jumpCount = 0;

            _currentSlopeCos = -Vector3.Dot(Vector3.down, hit.normal);

            _slopeNormal = hit.normal;

            if (_currentSlopeCos <= _slopeCos && _currentSlopeCos > _slideCos)
            {
                //Debug.Log("easy slope");

                _currentGround = GroundState.EasySlope;
            }
            else if (_currentSlopeCos <= _slideCos && _currentSlopeCos > _wallCos)
            {
                //Debug.Log("slide");

                _currentGround = GroundState.Sliding;

                _slideDir = Vector3.ProjectOnPlane(Vector3.down, hit.normal);
            }

            else if (Mathf.Abs(_currentSlopeCos - _horizonCos) <= _compareTolerance && _currentSlopeCos > _slopeCos)
            {
                _currentGround = GroundState.Horizontally;

                //Debug.Log("horizontal");
            }
        }

        private void Jump()
        {
            if (CanJump())
            {
                _jumpStarted = true;

                _currentState = MoveState.Jump;

                _currentGround = GroundState.None;

                _jumpCount++;
            }
        }

        private bool CanJump()
        {
            return ((_currentGround != GroundState.None) || (_jumpCount > 0 && _jumpCount < _config.Jump.MaxJumps));
        }

        private IEnumerator WallRunCoroutine()
        {
            yield return _wallRunConfig.WaitDuration;

            _playerView.ResetSideRotation();
            _currentState = MoveState.Jump;
            _rb.useGravity = true;
        }
    }
}