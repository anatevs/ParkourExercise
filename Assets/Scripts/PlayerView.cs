using UnityEngine;

namespace Gameplay
{
    public class PlayerView : MonoBehaviour
    {
        [SerializeField]
        private Transform _followPoint;

        [SerializeField]
        private CameraFollower _cameraFollower;

        private void LateUpdate()
        {
            _cameraFollower.Follow(_followPoint);
        }
    }
}