using UnityEngine;

namespace Gameplay
{
    [CreateAssetMenu(fileName = "JumpConfig",
        menuName = "Configs/JumpConfig")]
    public class JumpConfig : ScriptableObject
    {
        public Vector3 JumpVelocity => _jumpVelocity;
        public Vector3 SecondVelocity => _secondVelocity;
        public float AirSpeed => _airMoveSpeed;
        public int MaxJumps => _maxJumps;
        public Vector3 FallAcceleration => _fallAcceleration;

        [SerializeField]
        private float _jumpTimeMultiplier = 2f;

        [SerializeField]
        private float _jumpHeight = 2f;

        [SerializeField]
        private float _secondHeight = 3f;

        [SerializeField]
        private int _maxJumps = 2;

        [SerializeField]
        private float _airMoveSpeed = 0.5f;

        private Vector3 _jumpVelocity = Vector3.up;

        private Vector3 _secondVelocity = Vector3.up;

        private Vector3 _fallAcceleration;

        public void Init()
        {
            var squareMultiplier = _jumpTimeMultiplier * _jumpTimeMultiplier;

            _jumpVelocity = GetVelocity(_jumpHeight, squareMultiplier);

            _secondVelocity = GetVelocity(_secondHeight, squareMultiplier);

            _fallAcceleration = Physics.gravity.y * (squareMultiplier - 1) * Vector3.up;
        }

        private Vector3 GetVelocity(float height, float squareMultiplier)
        {
            var jumpSpeedY = Mathf.Sqrt(-2 * Physics.gravity.y * squareMultiplier * height);

            return Vector3.up * jumpSpeedY;
        }
    }
}