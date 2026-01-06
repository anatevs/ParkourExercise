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
        private LayerMask _groundedLayers;

        [SerializeField]
        private float _moveSpeed = 1;

        [SerializeField]
        private float _runSpeed = 2;

        [SerializeField]
        private float _jumpSpeedMultiplier = 3f;

        [SerializeField]
        private float _jumpHeight = 2f;

        [SerializeField]
        private float _groundCastDistance = 0.2f;

        [SerializeField]
        private float _castRaduisMultiplier = 0.9f;

        private float _castRadius;

        private bool _isGrounded = true;

        private int _jumpCount = 0;

        private Rigidbody _rb;

        private Collider _collider;

        private float _currentSpeed;

        private Vector3 _jumpVelocity = Vector3.up;

        private Vector3 _castOriginShift = Vector3.up;

        private float _groundDrag;

        private Vector3 _fallAcceleration;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();

            _currentSpeed = _moveSpeed;

            _collider = GetComponent<Collider>();

            _castRadius = _collider.bounds.size.x / 2 * _castRaduisMultiplier;

            _castOriginShift *= _castRadius;

            _groundDrag = _rb.drag;

            var jumpVelocityY = Mathf.Sqrt(-2 * Physics.gravity.y * _jumpSpeedMultiplier * _jumpHeight);

            _jumpVelocity *= jumpVelocityY;

            _fallAcceleration = Vector3.up * Physics.gravity.y * (_jumpSpeedMultiplier - 1);
        }

        private void OnEnable()
        {
            _input.OnJupmed += Jump;
        }

        private void OnDisable()
        {
            _input.OnJupmed -= Jump;
        }

        private void FixedUpdate()
        {
            _rb.AddForce(_input.Move * _currentSpeed);

            if (_jumpCount > 0)
            {
                Debug.Log(transform.position.y);
            }

            if (_rb.velocity.y < 0 &&
                Physics.SphereCast(transform.position + _castOriginShift, _castRadius,
                Vector3.down, out var hit, _groundCastDistance, _groundedLayers))
            {
                Debug.Log($"down hit {hit.point}, {hit.collider.gameObject.name}");

                _isGrounded = true;
                _rb.drag = _groundDrag;

                _jumpCount = 0;
            }

            if (!_isGrounded)
            {
                _rb.AddForce(_fallAcceleration * Time.fixedDeltaTime,
                    ForceMode.VelocityChange);
            }
        }

        private void Jump()
        {
            if (_isGrounded)
            {
                _rb.AddForce(_jumpVelocity, ForceMode.VelocityChange);

                _isGrounded = false;
                _rb.drag = 0;

                _jumpCount++;
            }
        }
    }
}