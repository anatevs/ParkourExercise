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
        public float SlideSpeed => _slideSpeed;
        public float CastRaduisMultiplier => _castRaduisMultiplier;
        public float SlopeAngle => _slopeAngle;
        public float SlideAngle => _slideAngle;
        public float WallAngle => _wallAngle;
        public float RotationSpeed => _rotSpeed;
        public float[] XRotRange => _xRotRange;
        public float WallRunZRot => _wallRunZRot;

        public JumpConfig Jump => _jumpConfig;

        [SerializeField]
        private LayerMask _groundedLayers;

        [SerializeField]
        private float _walkSpeed = 1f;

        [SerializeField]
        private float _runSpeed = 2f;

        [SerializeField]
        private float _slideSpeed = 3f;

        [SerializeField]
        private float _castRaduisMultiplier = 0.9f;

        [SerializeField]
        private float _slopeAngle = 5f;

        [SerializeField]
        private float _slideAngle = 30f;

        [SerializeField]
        private float _wallAngle = 85f;

        [SerializeField]
        private float _rotSpeed = 20f;

        [SerializeField]
        private float[] _xRotRange = { -45f, 45f };

        [SerializeField]
        private float _wallRunZRot = 45f;

        [SerializeField]
        private JumpConfig _jumpConfig;

        public void Init()
        {
            _jumpConfig.Init();
        }
    }
}