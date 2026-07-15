using Assets.Input;
using UnityEngine;

namespace Gameplay
{
    public class PlayerRotation : MonoBehaviour
    {
        [SerializeField]
        private InputHandler _input;

        [SerializeField]
        private PlayerView _playerView;

        [SerializeField]
        private PlayerControllerConfig _config;

        private float _xRotation;

        private void Update()
        {
            _xRotation -= _input.LookAngle.y;
            _xRotation = Mathf.Clamp(_xRotation, _config.XRotRange[0], _config.XRotRange[1]);

            //_playerView.FollowPoint.localRotation = Quaternion.Euler(_xRotation, 0, 0);

            transform.Rotate(Vector3.up, _input.LookAngle.x * _config.RotationSpeed * Time.deltaTime);
        }
    }
}