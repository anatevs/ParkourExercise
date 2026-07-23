using Gameplay;
using System;
using System.Collections;
using UnityEngine;

namespace UI
{
    public class DashCooldownPresenter : MonoBehaviour,
        IDisposable
    {
        [SerializeField]
        private DashCooldownView _view;

        private PlayerDash _playerDash;

        private DashConfig _dashConfig;

        public void Init(PlayerDash playerDash, DashConfig dashConfig)
        {
            _playerDash = playerDash;
            _dashConfig = dashConfig;

            _playerDash.OnDashStarted += ResetCooldown;

            SetViewValue(1f);
        }

        public void Dispose()
        {
            if (_playerDash != null)
            {
                _playerDash.OnDashStarted -= ResetCooldown;
            }
        }

        public void ResetCooldown()
        {
            SetViewValue(0);
            var endTime = Time.time + _dashConfig.CooldownTime;
            StartCoroutine(ShowProgress(endTime));
        }

        private IEnumerator ShowProgress(float endTime)
        {
            var progress = 0f;

            while (progress <= 1)
            {
                SetViewValue(progress);
                progress = 1 - (endTime - Time.time) / _dashConfig.CooldownTime;

                yield return null;
            }
        }

        private void SetViewValue(float value)
        {
            _view.SetCooldownValue(value, $"{(int)value * 100}%");
        }
    }
}