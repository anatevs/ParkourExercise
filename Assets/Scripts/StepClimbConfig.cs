using UnityEngine;

namespace Gameplay
{
    [CreateAssetMenu(fileName = "StepClimbingConfig",
        menuName = "Configs/StepClimbing")]
    public class StepClimbConfig : ScriptableObject
    {
        public float MaxStepHeight => _maxStepHeight;
        public float FeetHeight => _feetHeight;
        public float StepUpSpeed => _stepUpSpeed;
        public float CastStepDistanceAdd => _castStepDistanceAdd;
        public float StepHeightTolerance => _stepHeightTolerance;

        [SerializeField]
        private float _maxStepHeight = 0.25f;

        [SerializeField]
        private float _feetHeight = 0.1f;

        [SerializeField]
        private float _stepUpSpeed = 2f;

        [SerializeField]
        private float _castStepDistanceAdd = 0.5f;

        [SerializeField]
        private float _stepHeightTolerance = 0.02f;
    }
}