using UnityEngine;

namespace Gameplay
{
    [CreateAssetMenu(fileName = "WallRunConfig",
        menuName = "Configs/WallRun")]
    public class WallRunConfig : ScriptableObject
    {
        public LayerMask WallMask => _wall;
        public float CheckDistance => _checkDistance;
        public float MinHeight => _minHeight;
        public float CheckHeihgt => _checkHeight;
        public float MoveSpeed => _moveSpeed;
        public float WallRunZRot => _wallRunZRot;
        public float MaxDuration => _maxDuration;
        public WaitForSeconds WaitDuration => _waitDutation;

        [SerializeField]
        private LayerMask _wall;

        [SerializeField]
        private float _checkDistance = 1f;

        [SerializeField]
        private float _checkHeight = 1.5f;

        [SerializeField]
        private float _minHeight = 1.8f;

        [SerializeField]
        private float _moveSpeed = 1f;

        [SerializeField]
        private float _wallRunZRot = 45f;

        [SerializeField]
        private float _maxDuration = 2f;

        private WaitForSeconds _waitDutation;

        public void Init()
        {
            _waitDutation = new WaitForSeconds(_maxDuration);
        }
    }
}