public class PlayerStateMachine
{
    // === 필드 ===
    private IPlayerState _currentState;

    // 상태 변경하는 메서드
    public void ChangeState(IPlayerState nextState)
    {
        // 만약 다음 상태가 현재 상태랑 같거나 비어있으면 무시한다.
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
