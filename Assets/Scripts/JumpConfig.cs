using UnityEngine;

namespace Gameplay
{
    [CreateAssetMenu(fileName = "JumpConfig",
        menuName = "Configs/JumpConfig")]
    public class JumpConfig : ScriptableObject
    {
        public Vector3 JumpVelocity => _jumpVelocity;
        public int MaxJumps => _maxJumps;
        public Vector3 FallAcceleration => _fallAcceleration;

        [SerializeField]
        private float _jumpTimeMultiplier = 2f;

        [SerializeField]
        private float _jumpHeight = 2f;

        [SerializeField]
        private int _maxJumps = 2;

        private Vector3 _jumpVelocity = Vector3.up;

        private Vector3 _fallAcceleration;

        public void Init()
        {
            var squareMultiplier = _jumpTimeMultiplier * _jumpTimeMultiplier;

            var jumpVelocityY = Mathf.Sqrt(-2 * Physics.gravity.y * squareMultiplier * _jumpHeight);

            _jumpVelocity = Vector3.up * jumpVelocityY;

            _fallAcceleration = Vector3.up * Physics.gravity.y * (squareMultiplier - 1);
        }
    }
}