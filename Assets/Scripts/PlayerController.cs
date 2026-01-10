using Assets.Input;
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

        private Rigidbody _rb;

        private Collider _collider;

        private float _castRadius;

        private bool _isGrounded = true;

        private bool _onSlope = false;

        private bool _onSliding = false;

        private bool _zeroInputMove = true;

        private int _jumpCount = 0;

        private float _currentSpeed;

        private Vector3 _velocityChange = Vector3.zero;

        private Vector3 _castOriginShift = Vector3.up;

        private Vector3 _downCastDir;

        private float _groundDrag;

        private float _groundCastDistance;

        private readonly float _castDistanceAdd = 0.01f;

        private readonly float _velocityLerpCoef = 0.8f;

        private float _slopeCos = 0f;

        private float _minSlideCos;

        private void Awake()
        {
            _config.Init();

            _rb = GetComponent<Rigidbody>();

            _currentSpeed = _config.WalkSpeed;

            _collider = GetComponent<Collider>();

            _castRadius = _collider.bounds.size.x / 2 * _config.CastRaduisMultiplier;

            _castOriginShift *= _castRadius;

            _groundDrag = _rb.drag;

            _minSlideCos = Mathf.Cos(_config.SlideAngle * Mathf.Deg2Rad);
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

            _velocityChange = Vector3.Lerp(_velocityChange, _input.Move * _currentSpeed * Time.fixedDeltaTime, _velocityLerpCoef);
        }

        private void FixedUpdate()
        {
            if (_onSlope && _zeroInputMove)
            {
                _rb.isKinematic = true;

                return;
            }

            _rb.isKinematic = false;
            _rb.AddRelativeForce(_velocityChange, ForceMode.VelocityChange);

            if (_jumpCount > 0)
            {
                
            }


            if (_rb.velocity.y < 0)
            {
                _groundCastDistance = -_rb.velocity.y * Time.fixedDeltaTime + _castDistanceAdd;

                _downCastDir = (_onSlope || _onSliding) ? _rb.velocity : Vector3.down;

                if (Physics.SphereCast(transform.position + _castOriginShift, _castRadius,
                _downCastDir, out var hit, _groundCastDistance, _config.GroundedLayers))
                {
                    _isGrounded = true;
                    _rb.drag = _groundDrag;

                    _jumpCount = 0;

                    _slopeCos = -Vector3.Dot(Vector3.down, hit.normal);

                    if (_slopeCos > _minSlideCos && _slopeCos < 1)
                    {
                        _onSlope = true;

                        _onSliding = false;
                    }
                    else if (_slopeCos < _minSlideCos && _slopeCos > 0)
                    {
                        _onSlope = false;

                        _onSliding = true;
                    }
                }
            }
            else
            {
                _slopeCos = 1;

                _onSlope = false;
            }

            if (!_isGrounded)
            {
                _rb.AddForce(_config.FallAcceleration * Time.fixedDeltaTime,
                    ForceMode.VelocityChange);
            }
        }

        private void Jump()
        {
            if (_isGrounded)
            {
                _rb.isKinematic = false;
                _onSlope = false;
                _onSliding = false;

                _rb.AddForce(_config.JumpVelocity, ForceMode.VelocityChange);

                _isGrounded = false;
                _rb.drag = 0;

                _jumpCount++;
            }
        }
    }
}