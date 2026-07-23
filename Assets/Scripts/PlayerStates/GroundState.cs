using Assets.Input;
using UnityEngine;

namespace Gameplay
{
    public class GroundState : IPlayerState
    {
        public bool CanStand => _moveState != GroundMoveState.Squat || !IsUpperObstacle();

        private readonly PlayerController _player;

        private readonly InputHandler _input;

        private readonly float _defaultColliderHeight;

        private float _walkRunSpeed;

        private Vector3 _slopeNormal = Vector3.up;

        private Vector3 _slideDir;

        private GroundSlopeState _slopeState;

        private GroundMoveState _moveState;

        private SquatConfig _squatConfig;

        private bool _isSquatExit = false;

        private float _upCastDistance;
        private float _squatCastPointShift;

        public GroundState(PlayerController player,
            Vector3 slopeNormal,
            GroundSlopeState slopeState)
        {
            _player = player;
            _input = _player.Input;
            _slopeNormal = slopeNormal;
            _slopeState = slopeState;

            _walkRunSpeed = _player.Config.WalkSpeed;

            if (_slopeState == GroundSlopeState.Sliding)
            {
                _slideDir = Vector3.ProjectOnPlane(Vector3.down, slopeNormal);
            }

            _squatConfig = _player.Config.Squat;

            _defaultColliderHeight = _player.Collider.height;

            _upCastDistance = _defaultColliderHeight / 2 + _squatConfig.UpCastDistanceAdd;
            _squatCastPointShift = _squatConfig.Shift + _defaultColliderHeight / 2;

            //Debug.Log($"Ground STATE with slope {_slopeState}");

            //Debug.DrawRay(_player.transform.position, _slopeNormal, Color.red, 20);
        }

        public void Enter()
        {
            _player.CurrentStateType = MoveState.Ground;

            _input.OnSquat += HandleSquat;

            _player.OnSlopeChanged += ChangeSlope;
        }

        public void Exit()
        {
            _input.OnSquat -= HandleSquat;

            _player.OnSlopeChanged -= ChangeSlope;

            _player.Rb.isKinematic = false;

            if (_moveState == GroundMoveState.Squat)
            {
                EndSquat();
            }
        }


        private void ChangeSlope(Vector3 slopeNormal,
            GroundSlopeState slopeState)
        {
            _slopeNormal = slopeNormal;
            _slopeState = slopeState;

            if (_slopeState == GroundSlopeState.Sliding)
            {
                _slideDir = Vector3.ProjectOnPlane(Vector3.down, slopeNormal).normalized;
            }
        }



        public void FixedUpdate()
        {
            bool zeroInputMove = _input.ZeroMove;

            if (_moveState == GroundMoveState.Squat)
            {
                if (_isSquatExit && !IsUpperObstacle())
                {
                    EndSquat();
                }
            }
            else if (zeroInputMove)
            {
                _moveState = GroundMoveState.Idle;
            }
            else
            {
                _moveState = _input.IsRun ? GroundMoveState.Run : GroundMoveState.Walk;
                _walkRunSpeed = _input.IsRun ? _player.Config.RunSpeed : _player.Config.WalkSpeed;
            }

            _player.Rb.isKinematic = (_slopeState == GroundSlopeState.EasySlope) && zeroInputMove;


            if (_slopeState == GroundSlopeState.EasySlope)
            {
                if (!zeroInputMove)
                {
                    var inputPlayerRelative = _player.transform.TransformVector(_input.Move);

                    var slopeDir = Vector3.ProjectOnPlane(inputPlayerRelative, _slopeNormal);
                    //Debug.DrawRay(_player.transform.position, slopeDir, Color.magenta, 20);

                    _player.UpdateVelocityChange(_walkRunSpeed, slopeDir);
                }
            }
            else if (_slopeState == GroundSlopeState.Sliding)
            {
                _player.UpdateVelocityChange(_player.Config.SlideSpeed, _slideDir);
            }
            else
            {
                var inputPlayerRelative = _player.transform.TransformVector(_input.Move);
                _player.UpdateVelocityChange(_walkRunSpeed, inputPlayerRelative);
            }
        }

        private void HandleSquat()
        {
            if (_moveState == GroundMoveState.Squat)
            {
                if (IsUpperObstacle())
                {
                    _isSquatExit = !_isSquatExit;
                    return;
                }

                EndSquat();

                return;
            }

            var squatColliderHeight = _defaultColliderHeight - _squatConfig.Shift;

            SetColliderHeight(squatColliderHeight);

            ShiftPlayerTransform(-_squatConfig.Shift);

            _moveState = GroundMoveState.Squat;
            _player.DownCastAddSquat = _squatConfig.Shift;
        }

        private void SetColliderHeight(float height)
        {
            _player.Collider.height = height;
            var center = _player.Collider.center;
            center.y = _defaultColliderHeight - height / 2;

            _player.Collider.center = center;
        }

        private void ShiftPlayerTransform(float shift)
        {
            var playerPosition = _player.transform.position;
            playerPosition.y += shift;
            _player.transform.position = playerPosition;
        }

        private bool IsUpperObstacle()
        {
            var castPoint = _player.transform.position;

            castPoint.y += _squatCastPointShift;

            //Debug.DrawRay(castPoint, Vector3.up * _upCastDistance, Color.red, 30);

            return Physics.SphereCast(castPoint, _player.CastRadius, Vector3.up,
                out _, _upCastDistance, _squatConfig.ObstacleLayers);
        }

        private void EndSquat()
        {
            SetColliderHeight(_defaultColliderHeight);

            ShiftPlayerTransform(_squatConfig.Shift);

            _moveState = GroundMoveState.Idle; ////maybe not idle
            _player.DownCastAddSquat = 0f;
        }
    }
}