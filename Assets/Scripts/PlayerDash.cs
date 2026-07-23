using System;
using System.Collections;
using UnityEngine;

namespace Gameplay
{
    public class PlayerDash
    {
        public event Action OnDashStarted;

        private readonly PlayerController _player;

        private readonly DashConfig _config;

        private readonly WaitForSeconds _cooldownWait;

        private bool _canDash = true;

        public PlayerDash(PlayerController player)
        {
            _player = player;

            _config = _player.Config.Dash;

            _cooldownWait = new WaitForSeconds(_config.CooldownTime);
        }

        public void Dash()
        {
            if (!_canDash)
            {
                return;
            }

            var dashDir = _player.transform.forward;
            var dashCoef = _config.SpeedCoef;

            if (_player.CurrentStateType != MoveState.Ground)
            {
                dashDir = _player.Rb.velocity.normalized;
                dashCoef = _config.SpeedCoefAir;
            }

            _player.Rb.AddForce(dashCoef * dashDir, ForceMode.Impulse);

            _player.StartCoroutine(DashCooldown());

            OnDashStarted?.Invoke();
        }

        private IEnumerator DashCooldown()
        {
            _canDash = false;

            yield return _cooldownWait;

            _canDash = true;
        }
    }
}