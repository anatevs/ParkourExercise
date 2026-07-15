namespace Gameplay
{
    public enum MoveState
    {
        Idle = 0,
        Walk = 1,
        Run = 2,
        Jump = 3,
        WallRun = 4
    }

    public enum GroundState
    {
        None = 0,
        Horizontally = 1,
        EasySlope = 2,
        Sliding = 3
    }
}