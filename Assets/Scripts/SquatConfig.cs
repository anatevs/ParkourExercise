using UnityEngine;

namespace Gameplay
{
    [CreateAssetMenu(fileName = "SquatConfig",
        menuName = "Configs/Squat")]
    public class SquatConfig : ScriptableObject
    {
        public LayerMask ObstacleLayers => _obstacleLayers;
        public float SpeedCoef => _squatSpeedCoef;
        public float Shift => _squatShift;
        public float UpCastDistanceAdd => _upCastDistanceAdd;

        [SerializeField]
        private LayerMask _obstacleLayers;

        [SerializeField]
        private float _squatSpeedCoef = 0.8f;

        [SerializeField]
        private float _squatShift = 0.6f;

        [SerializeField]
        private float _upCastDistanceAdd = 0.2f;
    }
}