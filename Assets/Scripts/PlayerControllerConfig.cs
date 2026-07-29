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
        public float VelocityLerpCoef => _velocityLerpCoef;
        public float RotationSpeed => _rotSpeed;
        public float[] XRotRange => _xRotRange;
        public float CastRaduisMultiplier => _castRaduisMultiplier;
        public float DownCastDistanceAdd => _castDistanceAdd;
        public float DownCastYShift => _downCastYShift;
        public float SlopeCos => _slopeCos;
        public float SlideCos => _slideCos;
        public float WallCos => _wallCos;
        public float HorizonCos => 1f;

        public JumpConfig Jump => _jumpConfig;
        public WallRunConfig WallRun => _wallRunConfig;
        public SquatConfig Squat => _squatConfig;
        public DashConfig Dash => _dashConfig;
        public StepClimbConfig StepClimb => _stepClimbConfig;

        [SerializeField]
        private LayerMask _groundedLayers;

        [SerializeField]
        private float _walkSpeed = 1f;

        [SerializeField]
        private float _runSpeed = 2f;

        [SerializeField]
        private float _slideSpeed = 3f;

        [SerializeField]
        private float _velocityLerpCoef = 0.9f;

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

        [Header("Configs")]
        [SerializeField]
        private JumpConfig _jumpConfig;

        [SerializeField]
        private WallRunConfig _wallRunConfig;

        [SerializeField]
        private SquatConfig _squatConfig;

        [SerializeField]
        private DashConfig _dashConfig;

        [SerializeField]
        private StepClimbConfig _stepClimbConfig;

        [Header("Down cast")]
        [SerializeField]
        private float _castRaduisMultiplier = 0.9f;

        [SerializeField]
        private float _castDistanceAdd = 0.5f;

        [SerializeField]
        private float _downCastYShift = 0.2f;

        private float _slopeCos;

        private float _slideCos;

        private float _wallCos;


        public void Init()
        {
            _jumpConfig.Init();
            _wallRunConfig.Init();

            _slopeCos = Mathf.Cos(_slopeAngle * Mathf.Deg2Rad);
            _slideCos = Mathf.Cos(_slideAngle * Mathf.Deg2Rad);
            _wallCos = Mathf.Cos(_wallAngle * Mathf.Deg2Rad);
        }
    }
}