using UnityEngine;

namespace Gameplay
{
    public class JumpState : IPlayerState
    {
        private readonly PlayerController _player;

        private readonly JumpConfig _jumpConfig;

        private readonly WallRunConfig _wallRunConfig;

        private bool _jumpStarted = false;

        public JumpState(PlayerController player,
            JumpConfig jumpConfig,
            WallRunConfig wallRunConfig,
            bool isFirstPhase)
        {
            _player = player;
            _jumpConfig = jumpConfig;
            _wallRunConfig = wallRunConfig;
            _jumpStarted = isFirstPhase; //true - start jump by up force, false - falling phase
        }

        public void Enter()
        {
            _player.JumpForced = false;

            _player.CurrentStateType = MoveState.Jump;

            _player.JumpCount++;


            Debug.Log($"jump STATE is up: {_jumpStarted}");
        }

        public void Exit()
        {
            _player.JumpForced = false;
        }

        public void FixedUpdate()
        {
            if (_player.JumpForced) //check wall
            {
                var castPoint = _player.transform.position;
                castPoint.y = _wallRunConfig.CheckHeihgt;
                var wallRightSideSign = 0f;

                if (Physics.Raycast(castPoint, _player.transform.right, out var hit,
                    _wallRunConfig.CheckDistance, _wallRunConfig.WallMask))
                {
                    wallRightSideSign = 1;
                }

                if (wallRightSideSign == 0 &&
                    Physics.Raycast(castPoint, _player.transform.right * -1, out hit,
                    _wallRunConfig.CheckDistance, _wallRunConfig.WallMask))
                {
                    wallRightSideSign = -1;
                }

                if (wallRightSideSign != 0)
                {
                    _player.ChangeState(new WallRunState(hit, wallRightSideSign, _wallRunConfig, _player));
                    return;
                }
            }

            if (_player.JumpForced && _player.Rb.velocity.y < 0 && !_jumpStarted)
            {
                _player.JumpForced = false;
            }

            //add relative force part for slow air movement...?

            if (_jumpStarted)
            {
                _player.JumpForced = true;

                _player.Rb.isKinematic = false;
                _player.Rb.AddForce(_jumpConfig.JumpVelocity, ForceMode.VelocityChange);
                _player.Rb.drag = 0;
                _jumpStarted = false;
            }

            _player.Rb.AddForce(_jumpConfig.FallAcceleration * Time.fixedDeltaTime,
                    ForceMode.VelocityChange);
        }
    }
}