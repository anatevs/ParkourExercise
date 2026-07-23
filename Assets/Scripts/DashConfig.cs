using UnityEngine;

namespace Gameplay
{
    [CreateAssetMenu(fileName = "DashConfig",
        menuName = "Configs/Dash")]
    public class DashConfig : ScriptableObject
    {
        public float SpeedCoef => _speedCoef;
        public float SpeedCoefAir => _speedCoefAir;
        public float CooldownTime => _cooldownTime;

        [SerializeField]
        private float _speedCoef = 20f;

        [SerializeField]
        private float _speedCoefAir = 10f;

        [SerializeField]
        private float _cooldownTime = 5f;
    }
}