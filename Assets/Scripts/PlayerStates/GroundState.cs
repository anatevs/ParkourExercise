using Assets.Input;
using UnityEngine;

namespace Gameplay
{
    public class GroundState : IPlayerState
    {
        public bool CanStand => _moveState != GroundMoveState.Squat || !IsUpperObstacle();

        private readonly PlayerController _player;

        private readonly InputHandler _input;

        private readonly PlayerControllerConfig _config;

        private readonly float _defaultColliderHeight;

        private readonly SquatConfig _squatConfig;

        private readonly StepClimbConfig _stepConfig;

        private float _walkRunSpeed;

        private Vector3 _slopeNormal = Vector3.up;

        private Vector3 _slideDir;

        private GroundSlopeState _slopeState;

        private GroundMoveState _moveState;

        private bool _isSquatExit = false;

        private float _upCastDistance;
        private float _squatCastPointShift;

        private bool _isSteppingUp = false;
        private float _stepY;


        public GroundState(PlayerController player,
            InputHandler input,
            PlayerControllerConfig config,
            Vector3 slopeNormal,
            GroundSlopeState slopeState)
        {
            _player = player;
            _input = input;
            _config = config;
            _slopeNormal = slopeNormal;
            _slopeState = slopeState;

            _walkRunSpeed = _config.WalkSpeed;

            if (_slopeState == GroundSlopeState.Sliding)
            {
                _slideDir = Vector3.ProjectOnPlane(Vector3.down, slopeNormal);
            }

            _squatConfig = _config.Squat;
            _stepConfig = _config.StepClimb;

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
                _walkRunSpeed = _input.IsRun ? _config.RunSpeed : _config.WalkSpeed;
            }

            _player.Rb.isKinematic = (_slopeState == GroundSlopeState.EasySlope) && zeroInputMove;


            if (_slopeState == GroundSlopeState.EasySlope)
            {
                if (!zeroInputMove)
                {
                    var slopeDir = Vector3.ProjectOnPlane(_player.InputMoveRelative, _slopeNormal);
                    //Debug.DrawRay(_player.transform.position, slopeDir, Color.magenta, 20);

                    _player.UpdateVelocityChange(_walkRunSpeed, slopeDir);
                }
            }
            else if (_slopeState == GroundSlopeState.Sliding)
            {
                _player.UpdateVelocityChange(_config.SlideSpeed, _slideDir);
            }
            else
            {
                _player.UpdateVelocityChange(_walkRunSpeed, _player.InputMoveRelative);
            }

            if (_slopeState == GroundSlopeState.Horizontally)
            {
                CheckStep();
                HandleStepClimbing();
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

        private void CheckStep() //use this only at horizontal type moving and vertical step
        {
            var deltaTime = Time.fixedDeltaTime;

            var playerRadius = _player.Collider.radius;
            var sideCastShift = _config.CastRaduisMultiplier * playerRadius * Vector3.right;

            var horVelocity = _player.Rb.velocity;
            horVelocity.y = 0f;

            var castDistance = horVelocity.magnitude * deltaTime +
                _stepConfig.CastStepDistanceAdd + playerRadius;

            var feetCastPoints = new Vector3[3];

            feetCastPoints[0] = _player.transform.position;
            feetCastPoints[1] = _player.transform.TransformPoint(sideCastShift);
            feetCastPoints[2] = _player.transform.TransformPoint(-sideCastShift);

            var isStepFarther = false;
            RaycastHit feetHit = default;

            for (int i = 0; i < feetCastPoints.Length; i++)
            {
                feetCastPoints[i].y += _stepConfig.FeetHeight;

                var feetPoint = feetCastPoints[i];

                //Debug.DrawRay(feetPoint, _player.transform.forward * castDistance, Color.cyan);
                //var legPt = feetPoint;
                //legPt.y += _stepConfig.MaxStepHeight - _stepConfig.FeetHeight;
                //Debug.DrawRay(legPt, _player.transform.forward * castDistance, Color.blue);

                if (Physics.Raycast(feetPoint, _player.transform.forward, out feetHit, castDistance, _config.GroundedLayers) &&
                    feetHit.normal.y == 0)
                {
                    var legPoint = feetPoint;
                    legPoint.y += _stepConfig.MaxStepHeight - _stepConfig.FeetHeight;

                    if (Physics.Raycast(legPoint, _player.transform.forward, castDistance, _config.GroundedLayers))
                    {
                        isStepFarther = false;
                        break;
                    }

                    isStepFarther = true;
                }
            }

            var stepY = _stepConfig.MaxStepHeight;

            if (isStepFarther)
            {
                var downCastDistance = _stepConfig.MaxStepHeight + _config.DownCastDistanceAdd + playerRadius;
                var downCastPoint = feetHit.point;

                downCastPoint.y += _stepConfig.MaxStepHeight + playerRadius;

                //Debug.DrawRay(downCastPoint, Vector3.down * downCastDistance, Color.red, 20);

                if (Physics.SphereCast(downCastPoint, playerRadius, Vector3.down, out var hit,
                    downCastDistance, _config.GroundedLayers))
                {
                    stepY = hit.point.y;
                }

                _stepY = stepY;
                _isSteppingUp = true;
            }
        }

        private void HandleStepClimbing()
        {
            var deltaTime = Time.fixedDeltaTime;

            if (_isSteppingUp)
            {
                if (Mathf.Abs(_player.Rb.position.y - _stepY) <= _stepConfig.StepHeightTolerance)
                {
                    _isSteppingUp = false;

                    //Debug.DrawRay(_player.Rb.position, _player.transform.forward * -1, Color.green, 20);

                    return;
                }

                var targetPos = _player.Rb.position;
                var targetY = Mathf.MoveTowards(targetPos.y, _stepY, deltaTime * _stepConfig.StepUpSpeed);
                targetPos.y = targetY;

                _player.Rb.AddForce(-Physics.gravity, ForceMode.Acceleration);
                _player.Rb.MovePosition(targetPos);
            }
        }
    }
}