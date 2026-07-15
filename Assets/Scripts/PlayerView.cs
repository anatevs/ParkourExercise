using UnityEngine;

namespace Gameplay
{
    public class PlayerView : MonoBehaviour
    {
        public Transform FollowPoint => _followPoint;

        [SerializeField]
        private Transform _followPoint;

        [SerializeField]
        private CameraFollower _cameraFollower;

        private float _currentSideRot = 0f;

        private void LateUpdate()
        {
            _cameraFollower.Follow(_followPoint);
        }

        public void ApplySideRotation(float sideRotation)
        {
            _currentSideRot = sideRotation;
            _followPoint.Rotate(new Vector3(0, 0, _currentSideRot));
        }

        public void ResetSideRotation()
        {
            _followPoint.Rotate(new Vector3(0, 0, -_currentSideRot));
        }
    }
}