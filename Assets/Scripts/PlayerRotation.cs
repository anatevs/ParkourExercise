using Assets.Input;
using UnityEngine;

namespace Gameplay
{
    public class PlayerRotation : MonoBehaviour
    {
        [SerializeField]
        private InputHandler _input;

        [SerializeField]
        private Transform _cameraPoint;

        [SerializeField]
        private PlayerControllerConfig _config;

        private float _xRotation = 0f;

        private float _xRotLerpCoef = 0.5f;

        private float _currentSideRot = 0f;

        private bool _isViewRotation = true;

        private void Update()
        {
            if (_isViewRotation)
            {
                _xRotation -= _input.LookAngle.y;
                _xRotation = Mathf.Clamp(_xRotation, _config.XRotRange[0], _config.XRotRange[1]);

                var targetXRotation = Quaternion.Euler(_xRotation, 0, 0);
                var currentXRotation = _cameraPoint.localRotation;

                _cameraPoint.localRotation = Quaternion.Lerp(currentXRotation, targetXRotation, _xRotLerpCoef);
            }

            transform.Rotate(Vector3.up, _input.LookAngle.x * _config.RotationSpeed * Time.deltaTime);
        }

        public void ApplySideRotation(float sideRotation)
        {
            _isViewRotation = false;

            _currentSideRot = sideRotation;
            _cameraPoint.Rotate(new Vector3(0, 0, _currentSideRot));
        }

        public void ResetSideRotation()
        {
            _cameraPoint.Rotate(new Vector3(0, 0, -_currentSideRot));

            _isViewRotation = true;
        }
    }
}