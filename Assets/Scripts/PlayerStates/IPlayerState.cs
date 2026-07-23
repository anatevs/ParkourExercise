namespace Gameplay
{
    public interface IPlayerState
    {
        public void Enter();

        public void Exit();

        public void FixedUpdate();
    }
}