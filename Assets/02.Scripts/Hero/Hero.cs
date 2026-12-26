using System.Collections;
using UnityEngine;
using SurvivorState = CharacterTypes.SurvivorState;

public class Hero : MonoBehaviour
{
    [Header("컴포넌트")]
    [SerializeField] Mover _mover;
    [SerializeField] Jumper _jumper;
    [SerializeField] GroundSensor _groundSensor;
    [SerializeField] AnimatorHandler _animatorHandler;
    [SerializeField] private SurvivorState _survivorState;
    [SerializeField] private SurvivorMovementSettings _movementSettings;

    [Header("바라보는 방향")]
    [SerializeField] Transform _lookDir;

    [Header("점프 제한")]
    [SerializeField] float _jumpLimitValue;
    bool _canJump;

    Coroutine _jumpLimitRoutine;

    public AnimatorHandler AnimatorHandler => _animatorHandler;
    public SurvivorState SurvivorState => _survivorState;

    private void OnEnable()
    {
        _canJump = true;
        SetSurvivorState(_survivorState);
    }

    public void SetSurvivorState(SurvivorState state)
    {
        _survivorState = state;
        if (_animatorHandler != null)
            _animatorHandler.SetSurvivorState(state);
    }

    public void HandleMove(Vector3 direction)
    {
        if (_mover != null)
            _mover.Move(direction, _movementSettings != null ? _movementSettings.GetSpeed(_survivorState) : null);

        if (_animatorHandler != null)
        {
            _animatorHandler.SetSurvivorState(_survivorState);
            _animatorHandler.HandleMoved(_mover != null ? _mover.Velocity : Vector3.zero);
        }
    }

    public void HandleJump()
    {
        if(_jumper == null) return;
        if (_groundSensor != null && _groundSensor.IsGrounded == true && _canJump == true)
        {
            _jumper.Jump();
            _animatorHandler.HandleJump();
            _jumpLimitRoutine = StartCoroutine(JumpLimitRoutine());
        }
    }

    IEnumerator JumpLimitRoutine()
    {
        _canJump = false;
        yield return new WaitForSeconds(_jumpLimitValue);
        _canJump = true;
    }
}
