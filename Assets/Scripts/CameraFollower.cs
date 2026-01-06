using UnityEngine;

namespace Gameplay
{
    public class CameraFollower : MonoBehaviour
    {
        [SerializeField]
        private Transform _followPoint;

        private void LateUpdate()
        {
            transform.position = _followPoint.position;
        }
    }
}