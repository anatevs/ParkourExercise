using UnityEngine;

namespace Gameplay
{
    public class CameraFollower : MonoBehaviour
    {
        public void Follow(Transform followPoint)
        {
            transform.SetPositionAndRotation
                (followPoint.position, followPoint.localRotation);
        }
    }
}