using UnityEngine;

namespace Gameplay
{
    [CreateAssetMenu(fileName = "PlayerControllerConfig",
        menuName = "Configs/PlayerController")]
    public class PlayerControllerConfig : ScriptableObject
    {
        public LayerMask GroundedLayers => _groundedLayers;
        public float WalkSpeed => _walkSpeed;
        public float RunSpeed => _runSpeed;
        public float CastRaduisMultiplier => _castRaduisMultiplier;
        public float SlideAngle => _slideAngle;
        public Vector3 JumpVelocity => _jumpVelocity;
        public Vector3 FallAcceleration => _fallAcceleration;

        public float[] XRotRange => _xRotRange;

        [SerializeField]
        private LayerMask _groundedLayers;

        [SerializeField]
        private float _walkSpeed = 1f;

        [SerializeField]
        private float _runSpeed = 2f;

        [SerializeField]
        private float _jumpTimeDivider = 2f;

        [SerializeField]
        private float _jumpHeight = 2f;

        [SerializeField]
        private float _castRaduisMultiplier = 0.9f;

        [SerializeField]
        private float[] _xRotRange = { -45f, 45f };

        [SerializeField]
        private float _slideAngle = 30f;

        private Vector3 _jumpVelocity = Vector3.up;

        private Vector3 _fallAcceleration;

        private float _walkRunMultiplier = 1.5f;

        public void Init()
        {
            var squareDivider = _jumpTimeDivider * _jumpTimeDivider;

            var jumpVelocityY = Mathf.Sqrt(-2 * Physics.gravity.y * squareDivider * _jumpHeight);

            _jumpVelocity = Vector3.up * jumpVelocityY;

            _fallAcceleration = Vector3.up * Physics.gravity.y * (squareDivider - 1);

            if (_walkSpeed >= _runSpeed)
            {
                _runSpeed = _walkSpeed * _walkRunMultiplier;
            }
        }
    }
}