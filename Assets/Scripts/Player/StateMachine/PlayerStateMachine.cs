public class PlayerStateMachine
{
    // === 필드 ===
    private IPlayerState _currentState;

    public void ChangeState(IPlayerState nextState)
    {
        if (nextState == _currentState || nextState == null)
        {
            return;
        }

        if (_currentState != null)
        {
            _currentState.Exit();
        }
        _currentState = nextState;
        _currentState.Enter();
    }

    public void Tick()
    {
        if (_currentState != null)
        {
            _currentState.Tick();
        }
    }
}
