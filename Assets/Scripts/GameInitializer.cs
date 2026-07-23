using UI;
using UnityEngine;

namespace Gameplay
{
    public class GameInitializer : MonoBehaviour
    {
        [SerializeField]
        private PlayerController _player;

        [SerializeField]
        private DashCooldownPresenter _dashCooldownPresenter;

        private void Start()
        {
            _dashCooldownPresenter.Init(_player.PlayerDash, _player.Config.Dash);
        }

        private void OnDestroy()
        {
            _dashCooldownPresenter.Dispose();
        }
    }
}