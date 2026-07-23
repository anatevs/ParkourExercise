namespace Gameplay
{
    public enum MoveState
    {
        Ground = 0,
        Jump = 1,
        WallRun = 2
    }

    public enum GroundMoveState
    {
        Idle = 0,
        Walk = 1,
        Run = 2,
        Squat = 3
    }

    public enum GroundSlopeState
    {
        None = 0,
        Horizontally = 1,
        EasySlope = 2,
        Sliding = 3
    }
}