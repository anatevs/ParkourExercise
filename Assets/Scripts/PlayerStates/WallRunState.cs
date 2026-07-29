using Assets.Input;
using System.Collections;
using UnityEngine;

namespace Gameplay
{
    public class WallRunState : IPlayerState
    {
        private readonly RaycastHit _hit;
        private readonly float _wallRightSideSign;
        private readonly WallRunConfig _config;

        private readonly PlayerController _player;
        private readonly InputHandler _input;

        private Vector3 _wallNormal;
        private float _wallForwardSign;

        private Coroutine _wallRunCoroutine;
        private float _timer = 0;

        public WallRunState(PlayerController player,
            InputHandler input,
            RaycastHit hit,
            float wallRightSideSign,
            WallRunConfig config)
        {
            _hit = hit;
            _wallRightSideSign = wallRightSideSign;
            _config = config;

            _player = player;
            _input = input;
        }

        public void Enter()
        {
            _player.CurrentStateType = MoveState.WallRun;

            _wallNormal = _hit.normal;

            var rotSign = -Vector3.Dot(_player.transform.right, _wallNormal);
            var normalRightSign = -Vector3.Dot(Vector3.right, _wallNormal);
            _wallForwardSign = rotSign * normalRightSign;

            _player.VelocityChange = Vector3.zero;

            _player.Rb.useGravity = false;

            var currentHorVelocity = _player.Rb.velocity;
            currentHorVelocity.y = 0;
            _player.Rb.velocity = Vector3.ProjectOnPlane(currentHorVelocity, _wallNormal).normalized * _config.MoveSpeed;

            _player.Rb.angularVelocity = Vector3.zero;

            _player.Rotation.ApplySideRotation(rotSign * _config.WallRunZRot);

            _timer = 0f;

            _wallRunCoroutine = _player.StartCoroutine(WallRunCoroutine());
        }

        public void Exit()
        {
            if (_wallRunCoroutine != null)
            {
                _player.StopCoroutine(_wallRunCoroutine);
            }

            _player.Rotation.ResetSideRotation();

            _player.Rb.useGravity = true;
        }

        public void FixedUpdate()
        {
            var wallRelMoveDir = (Vector3.ProjectOnPlane(_input.Move, _wallNormal) * _wallForwardSign).normalized;
            //Debug.DrawRay(_player.transform.position, wallRelMoveDir, Color.yellow, 10);

            _player.UpdateVelocityChange(_config.MoveSpeed, wallRelMoveDir);
        }

        private IEnumerator WallRunCoroutine()
        {
            while (_timer < _config.MaxDuration)
            {
                if (!Physics.Raycast(_player.transform.position, _player.transform.right * _wallRightSideSign,
                    _config.CheckDistance, _config.WallMask))
                {
                    //Debug.DrawRay(_player.transform.position, _player.transform.right * _wallRightSideSign * _config.CheckDistance, Color.green, 20);
                    //Debug.DrawRay(_player.transform.position, _player.transform.up * _config.CheckDistance * -1, Color.blue, 20);

                    //Debug.Log("stop wall run as wall ended");

                    EndWallRun();

                    yield break;
                }

                _timer += Time.deltaTime;

                yield return null;
            }

            EndWallRun();
        }

        private void EndWallRun()
        {
            _player.ChangeState(new JumpState(_player, _player.Config.Jump, _config, false));
        }
    }
}